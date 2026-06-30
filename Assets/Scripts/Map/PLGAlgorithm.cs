using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Cinemachine;
using UnityEngine.UI;
using TMPro;

public class PLGAlgorithm : MonoBehaviour
{
    //public BoxCollider2D worldBoundary;

    [Header("Dungeon Settings")]
    public int dungeonWidth = 20;
    public int dungeonHeight = 20;
    public int minLeafSize = 8;
    public int minRoomSize = 6; 
    public int maxIterations = 4;

    [Header("Tilemap References")]
    public Tilemap wallTilemap;
    public Tilemap floorTilemap;
    //public Tilemap exitTilemap;
    public TileBase floorTile;
    public TileBase wallTile;
    //public TileBase exitTile;

    [Header("Exit Settings")]
    public GameObject exitPrefab;
    private GameObject exitInstance;

    [Header("Item Spawn Settings")]
    public GameObject itemPrefab;
    public int baseItemCount = 1;

    [Header("Boss Settings")]
    public GameObject bossPrefab;
    public bool isBossAlive = false;

    [Header("Boss Runtime Data")]
    public Vector3Int bossTilePosition;
    public bool exitSpawned = false;

    public GameObject coinPrefab;
    public int baseCoinPerLevel = 4;

    private List<BSPLeaf> leaves = new List<BSPLeaf>();
    private List<RectInt> rooms = new List<RectInt>();

    public Transform player;
    public BSPLeaf rootLeaf;

    public GameObject playerPrefab;
    private GameObject playerInstance;
    public GameObject enemyMeleePrefab;
    public GameObject enemyRangePrefab;
    public int baseEnemyCount = 1;
    public int currentLevel = 1;

    public CinemachineVirtualCamera vcam;
    public TilemapVisualizers tilemapVisualizer;
    //public List<Vector3> roomCentersWorld = new List<Vector3>();
    public float minExitDistanceFromPlayer = 8f;

    void Start()
    {

        BuildLevel();
    }

    bool IsBossLevel()
    {
        return currentLevel % 5 == 0;
    }

    public void BuildLevel()
    {
        GenerateDungeon();
        SpawnPlayer();
        if (IsBossLevel())
        {
            SpawnBoss();
            SpawnEnemiesForBossLevel(); //  enemy tetap muncul
        }
        else
        {
            SpawnEnemies();
            SpawnExit(); // hanya level normal
        }
        
        SpawnItems();
        SpawnCoins();
        
    }


    public void GenerateDungeon()
    {
        ClearOldObjects();
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
        leaves.Clear();
        rooms.Clear();

        // buat root dan daftar leaf awal
        BSPLeaf root = new BSPLeaf(new RectInt(0, 0, dungeonWidth, dungeonHeight));
        leaves.Add(root);

        // lakukan split beberapa iterasi (atau sampai tidak ada split lagi)
        bool didSplit = true;
        for (int i = 0; i < maxIterations && didSplit; i++)
        {
            didSplit = false;
            List<BSPLeaf> newLeaves = new List<BSPLeaf>();

            foreach (var leaf in leaves)
            {
                // hanya split leaf yang belum punya child
                if (leaf.leftChild == null && leaf.rightChild == null)
                {
                    // hanya split jika ukuran memungkinkan (harus cukup besar untuk dua bagian)
                    if (leaf.area.width >= minLeafSize * 2 || leaf.area.height >= minLeafSize * 2)
                    {
                        if (leaf.Split(minLeafSize))
                        {
                            newLeaves.Add(leaf.leftChild);
                            newLeaves.Add(leaf.rightChild);
                            didSplit = true;
                        }
                    }
                }
            }

            if (newLeaves.Count > 0)
                leaves.AddRange(newLeaves);
        }

        // buat room di masing-masing leaf (rekursif dari root)
        root.CreateRoom(minRoomSize);

        // kumpulkan semua room (leaf paling bawah)
        CollectRooms(root);

        // gambar dungeon: isi semua dengan wall lalu tulis rooms sebagai floor
        DrawDungeon();

        // setelah walls+rooms digambar, buat corridor yang akan mengganti wall -> floor
        CreateCorridorsLeaf(root);

        FixWalls();
        SealMapEdges();

        wallTilemap.CompressBounds();
        floorTilemap.CompressBounds();

        tilemapVisualizer.RefreshColliders();
    }

    public void CollectRooms(BSPLeaf leaf)
    {
        if (leaf == null) return;

        if (leaf.leftChild == null && leaf.rightChild == null && leaf.room.width > 0 && leaf.room.height > 0)
        {
            rooms.Add(leaf.room);
        }
        else
        {
            CollectRooms(leaf.leftChild);
            CollectRooms(leaf.rightChild);
        }
    }

    public void DrawDungeon()
    {
        // 1) Isi seluruh area dengan wall
        for (int x = 0; x < dungeonWidth; x++)
        {
            for (int y = 0; y < dungeonHeight; y++)
            {
                wallTilemap.SetTile(new Vector3Int(x, y, 0), wallTile);
            }
        }

        // 2) Gambar setiap room sebagai floor (meng-overwrite wall)
        foreach (var room in rooms)
        {
            for (int x = room.xMin; x < room.xMax; x++)
            {
                for (int y = room.yMin; y < room.yMax; y++)
                {
                    floorTilemap.SetTile(new Vector3Int(x, y, 0), floorTile);
                    wallTilemap.SetTile(new Vector3Int(x, y, 0), null); // pastikan tidak ada wall di atas floor
                }
            }
        }

        // 3) Tutup pinggir dungeon dengan wall (biar tidak ada floor yang bocor keluar)
        for (int x = 0; x < dungeonWidth; x++)
        {
            wallTilemap.SetTile(new Vector3Int(x, 0, 0), wallTile);
            wallTilemap.SetTile(new Vector3Int(x, dungeonHeight - 1, 0), wallTile);
        }

        for (int y = 0; y < dungeonHeight; y++)
        {
            wallTilemap.SetTile(new Vector3Int(0, y, 0), wallTile);
            wallTilemap.SetTile(new Vector3Int(dungeonWidth - 1, y, 0), wallTile);
        }
    }

    // rekursif: hubungkan setiap pasangan child (menggambar corridor sebagai floor)
    void CreateCorridorsLeaf(BSPLeaf leaf)
    {
        if (leaf == null) return;

        if (leaf.leftChild != null && leaf.rightChild != null)
        {
            // koneksi rekursif dulu
            CreateCorridorsLeaf(leaf.leftChild);
            CreateCorridorsLeaf(leaf.rightChild);

            Vector2Int a = GetRoomCenter(leaf.leftChild);
            Vector2Int b = GetRoomCenter(leaf.rightChild);

            if (a != Vector2Int.zero && b != Vector2Int.zero)
                CreateCorridor(a, b);
        }
    }

    Vector2Int GetRoomCenter(BSPLeaf leaf)
    {
        if (leaf == null) return Vector2Int.zero;
        if (leaf.room.width > 0 && leaf.room.height > 0) return leaf.roomCenter;
        if (leaf.leftChild != null)
        {
            var c = GetRoomCenter(leaf.leftChild);
            if (c != Vector2Int.zero) return c;
        }
        if (leaf.rightChild != null)
        {
            var c = GetRoomCenter(leaf.rightChild);
            if (c != Vector2Int.zero) return c;
        }
        return Vector2Int.zero;
    }

    void CreateCorridor(Vector2Int from, Vector2Int to)
    {
        Vector2Int current = from;

        while (current.x != to.x)
        {
            SetWideFloor(current, true); // arah horizontal
            current.x += (to.x > current.x) ? 1 : -1;
        }

        while (current.y != to.y)
        {
            SetWideFloor(current, false); // arah vertikal
            current.y += (to.y > current.y) ? 1 : -1;
        }

        SetWideFloor(current, true);
    }

    void FixWalls()
    {
        for (int x = 0; x < dungeonWidth; x++)
        {
            for (int y = 0; y < dungeonHeight; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                // jika tile ini kosong di floor, tapi di sekitar ada floor -> jadikan wall
                if (floorTilemap.GetTile(pos) == null)
                {
                    bool nearFloor = false;

                    // cek 8 arah di sekitar tile
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            if (dx == 0 && dy == 0) continue;

                            Vector3Int check = new Vector3Int(x + dx, y + dy, 0);
                            if (floorTilemap.GetTile(check) != null)
                            {
                                nearFloor = true;
                                break;
                            }
                        }
                        if (nearFloor) break;
                    }

                    // kalau dekat floor, tapi belum ada wall, pasang wall
                    if (nearFloor && wallTilemap.GetTile(pos) == null && floorTilemap.GetTile(pos) == null)
                    {
                        wallTilemap.SetTile(pos, wallTile);
                    }
                }
            }
        }
    }

    public void SpawnPlayer()
    {
        if (rooms.Count == 0 || playerPrefab == null) return;

        // pilih ruangan random
        RectInt room = rooms[Random.Range(0, rooms.Count)];

        // Cari posisi lantai
        int x = Random.Range(room.x + 1, room.xMax - 1);
        int y = Random.Range(room.y + 1, room.yMax - 1);
        Vector3 spawnPos = new Vector3(x + 0.5f, y + 0.5f, 0f);

        // spawn player jika belum ada
        if (playerInstance == null)
        {
            playerInstance = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            playerInstance.transform.position = spawnPos;
            playerInstance.SetActive(true);
        }

        if (vcam != null && playerInstance != null)
        {
            vcam.Follow = playerInstance.transform;
        }
    }
    public void SpawnEnemies()
    {
        if (rooms.Count == 0 || enemyMeleePrefab == null || enemyRangePrefab == null)
            return;

        // Acak urutan rooms biar spawn tidak selalu di room awal
        List<RectInt> shuffledRooms = new List<RectInt>(rooms);
        for (int i = 0; i < shuffledRooms.Count; i++)
        {
            RectInt temp = shuffledRooms[i];
            int randIndex = Random.Range(i, shuffledRooms.Count);
            shuffledRooms[i] = shuffledRooms[randIndex];
            shuffledRooms[randIndex] = temp;
        }

        // Tentukan total musuh yang ingin muncul di level ini
        int totalEnemies = Mathf.Clamp(baseEnemyCount, 1, 20);

        // Jika level pertama, hanya spawn 1 musuh
        if (currentLevel == 1)
            totalEnemies = 1;

        int spawnedCount = 0;

        foreach (var room in shuffledRooms)
        {
            if (spawnedCount >= totalEnemies)
                break;

            // Spawn 1 musuh per ruangan sampai jumlah total terpenuhi
            Vector3Int spawnTile = GetRandomFloorTileInRoom(room);
            if (spawnTile == Vector3Int.zero)
                continue;

            if (IsBossLevel() && spawnTile == bossTilePosition)
                continue;

            Vector3 spawnPos = floorTilemap.CellToWorld(spawnTile) + new Vector3(0.5f, 0.5f, 0);
            if (playerInstance != null && Vector3.Distance(spawnPos, playerInstance.transform.position) < 4f)
            {
                continue;
            }

            int enemyType = Random.Range(1, 3); // 1 = melee, 2 = range
            GameObject prefabToSpawn =
                enemyType == 1 ? enemyMeleePrefab : enemyRangePrefab;

            GameObject enemyObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

            // Set tag
            if (enemyObj.CompareTag("Untagged"))
                enemyObj.tag = "Enemy";

            EnemyBehaviour eBehaviour = enemyObj.GetComponent<EnemyBehaviour>();
            eBehaviour.enemyType = enemyType;


            EnemyHealth eHealth = enemyObj.GetComponent<EnemyHealth>();
            eHealth.maxHealth += 2.5f * currentLevel;

            EnemyAttack eAttack = enemyObj.GetComponent<EnemyAttack>();
            if(eBehaviour.enemyType == 1)
            {
                PEnemy1 p1 = eAttack.attackObj1.GetComponent<PEnemy1>();
                p1.dmg = p1.baseDmg + (2f * currentLevel);
            }
            else if(eBehaviour.enemyType == 2)
            {
                PEnemy2 p2 = eAttack.attackObj2.GetComponent<PEnemy2>();
                p2.dmg = p2.baseDmg + (int)(2f * currentLevel);
            }

            // Set area ruangan untuk patrol
            EnemyPatrol patrol = enemyObj.GetComponent<EnemyPatrol>();
            if (patrol != null)
                patrol.SetRoomBounds(room);

            // Set referensi player ke EnemyChase
            var chase = enemyObj.GetComponent<EnemyChase>();
            if (chase != null && chase.player == null && playerInstance != null)
                chase.player = playerInstance;

            spawnedCount++;
        }

        Debug.Log($"Level {currentLevel}: Spawned {spawnedCount} enemies");
    }

    public void SpawnBoss()
    {
        if (!IsBossLevel() || bossPrefab == null || rooms.Count == 0)
            return;

        // Pilih ruangan terbesar untuk boss
        RectInt bossRoom = rooms[0];
        foreach (var room in rooms)
        {
            if (room.width * room.height > bossRoom.width * bossRoom.height)
                bossRoom = room;
        }

        Vector3Int spawnTile = GetRandomFloorTileInRoom(bossRoom);
        if (spawnTile == Vector3Int.zero)
            return;

        Vector3 spawnPos =
            floorTilemap.CellToWorld(spawnTile) + new Vector3(0.5f, 0.5f, 0);

        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        boss.tag = "Boss";

        EnemyHealth eb = boss.GetComponent<EnemyHealth>();
        if (eb != null)
        {
            int bossLevel = currentLevel / 5 + 1;

            float bossMultiplier = 3f + (bossLevel - 1) * 0.75f;

            eb.SetBossHealth(bossMultiplier);
        }

        // Simpan posisi boss
        bossTilePosition = spawnTile;

        isBossAlive = true;
        exitSpawned = false;

        Debug.Log(
            $"BOSS SPAWNED | BossLevel={currentLevel / 5 + 1} | HP={eb.maxHealth}"
        );
    }


    void SpawnEnemiesForBossLevel()
    {
        int originalEnemyCount = baseEnemyCount;

        // Kurangi jumlah enemy di boss level
        baseEnemyCount = Mathf.Max(1, baseEnemyCount / 2);

        SpawnEnemies();

        // Kembalikan ke nilai semula
        baseEnemyCount = originalEnemyCount;
    }

    public void OnBossDefeated()
    {
        Debug.Log("OnBossDefeated TERPANGGIL");

        isBossAlive = false;

        Debug.Log("Boss tile pos = " + bossTilePosition);

        SpawnExitAtBoss();
    }

    public void SpawnItems()
    {
        if (rooms.Count == 0 || itemPrefab == null)
            return;

        // Hitung jumlah item berdasarkan level
        int itemCount = Mathf.Max(1, (currentLevel + 1) / 2);

        int spawned = 0;
        int safety = 0;

        while (spawned < itemCount && safety < 50)
        {
            safety++;

            // Pilih ruangan acak
            RectInt room = rooms[Random.Range(0, rooms.Count)];

            Vector3Int spawnTile = GetRandomFloorTileInRoom(room);
            if (spawnTile == Vector3Int.zero)
                continue;

            // Cegah tertutup wall visual
            if (wallTilemap.HasTile(spawnTile + Vector3Int.up))
                continue;

            Vector3 spawnPos = floorTilemap.GetCellCenterWorld(spawnTile);
            Instantiate(itemPrefab, spawnPos, Quaternion.identity);

            spawned++;
        }

        Debug.Log($"Level {currentLevel}: Spawned {spawned} items");
    }

    public void SpawnCoins()
    {
        if (rooms.Count == 0 || coinPrefab == null)
            return;

        int coinCount = currentLevel + 1;

        int spawned = 0;
        int safety = 0;

        List<Vector3> spawnedPositions = new List<Vector3>();

        // Ambil semua chest & exit berdasarkan tag
        GameObject[] chests = GameObject.FindGameObjectsWithTag("Item");
        GameObject[] exits = GameObject.FindGameObjectsWithTag("Exit");

        while (spawned < coinCount && safety < 300)
        {
            safety++;

            RectInt room = rooms[Random.Range(0, rooms.Count)];
            Vector3Int spawnTile = GetRandomFloorTileInRoom(room);

            if (spawnTile == Vector3Int.zero)
                continue;

            Vector3 spawnPos = floorTilemap.GetCellCenterWorld(spawnTile);

            bool invalid = false;

            //  Jarak antar coin
            float minCoinDistance = 1.2f;
            foreach (var pos in spawnedPositions)
            {
                if (Vector3.Distance(pos, spawnPos) < minCoinDistance)
                {
                    invalid = true;
                    break;
                }
            }
            if (invalid) continue;

            //  Jarak ke CHEST
            float minChestDistance = 1.5f;
            foreach (var chest in chests)
            {
                if (Vector3.Distance(chest.transform.position, spawnPos) < minChestDistance)
                {
                    invalid = true;
                    break;
                }
            }
            if (invalid) continue;

            //  Jarak ke EXIT
            float minExitDistance = 2.0f;
            foreach (var exit in exits)
            {
                if (Vector3.Distance(exit.transform.position, spawnPos) < minExitDistance)
                {
                    invalid = true;
                    break;
                }
            }
            if (invalid) continue;

            //  Spawn coin
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            spawnedPositions.Add(spawnPos);
            spawned++;
        }

        Debug.Log($"Level {currentLevel}: Spawned {spawned} coins");
    }


    public void SpawnExit()
    {
        if (exitPrefab == null || rooms.Count == 0)
            return;

        if (exitInstance != null)
            Destroy(exitInstance);

        RectInt room = rooms[Random.Range(0, rooms.Count)];
        Vector3Int tile = Vector3Int.zero;
        int safety = 0;

        while (tile == Vector3Int.zero && safety < 50)
        {
            safety++;
            int x = Random.Range(room.xMin + 2, room.xMax - 2);
            int y = Random.Range(room.yMin + 2, room.yMax - 2);
            Vector3Int candidate = new Vector3Int(x, y, 0);

            if (floorTilemap.HasTile(candidate))
                tile = candidate;
        }

        if (tile == Vector3Int.zero)
            return;

        Vector3 spawnPos = floorTilemap.GetCellCenterWorld(tile);
        exitInstance = Instantiate(exitPrefab, spawnPos, Quaternion.identity);
    }


    Vector3Int GetRandomFloorTileInRoom(RectInt room)
    {
        List<Vector3Int> validTiles = new List<Vector3Int>();

        for (int x = room.xMin + 2; x < room.xMax - 2; x++)
        {
            for (int y = room.yMin + 2; y < room.yMax - 2; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (floorTilemap.HasTile(pos) && !wallTilemap.HasTile(pos))
                {
                    validTiles.Add(pos);
                }
            }
        }

        // Safety check: jika ruangan ini tidak ada tile lantai yang valid
        if (validTiles.Count == 0)
        {
            Debug.LogWarning($"Room {room} tidak punya floor valid!");
            return Vector3Int.zero;
        }

        // Random benar-benar acak dari seluruh tile di ruangan itu
        return validTiles[Random.Range(0, validTiles.Count)];
    }

    public void SpawnExitAtBoss()
    {
        if (exitPrefab == null)
            return;

        // hapus exit lama kalau ada
        if (exitInstance != null)
            Destroy(exitInstance);

        // pastikan tile boss valid
        if (!floorTilemap.HasTile(bossTilePosition))
        {
            Debug.LogWarning("Boss tile bukan floor, exit gagal spawn");
            return;
        }

        Vector3 spawnPos =
            floorTilemap.GetCellCenterWorld(bossTilePosition);

        exitInstance = Instantiate(exitPrefab, spawnPos, Quaternion.identity);

        Debug.Log("EXIT SPAWNED DI POSISI BOSS");
    }

    public void SetWideFloor(Vector2Int pos, bool horizontal)
    {
        Vector3Int mainTile = new Vector3Int(pos.x, pos.y, 0);
        floorTilemap.SetTile(mainTile, floorTile);
        wallTilemap.SetTile(mainTile, null);

        if (horizontal)
        {
            // Buat lebar ke atas dan bawah
            for (int dy = -1; dy <= 1; dy++)
            {
                Vector3Int offset = new Vector3Int(pos.x, pos.y + dy, 0);
                floorTilemap.SetTile(offset, floorTile);
                wallTilemap.SetTile(offset, null);
            }
        }
        else
        {
            // Buat lebar ke kiri dan kanan
            for (int dx = -1; dx <= 1; dx++)
            {
                Vector3Int offset = new Vector3Int(pos.x + dx, pos.y, 0);
                floorTilemap.SetTile(offset, floorTile);
                wallTilemap.SetTile(offset, null);
            }
        }
    }

    void SealMapEdges()
    {
        // Loop seluruh sisi luar dungeon
        for (int x = 0; x < dungeonWidth; x++)
        {
            for (int y = 0; y < dungeonHeight; y++)
            {
                // Jika posisi di tepi (x==0, y==0, x==max-1, y==max-1)
                if (x == 0 || y == 0 || x == dungeonWidth - 1 || y == dungeonHeight - 1)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);

                    // Hapus floor yang mungkin bocor
                    floorTilemap.SetTile(pos, null);

                    // Pastikan ada wall
                    wallTilemap.SetTile(pos, wallTile);
                }
            }
        }
    }

    void ClearOldObjects()
    {
        foreach (var enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(enemy);
        }
        foreach (var item in GameObject.FindGameObjectsWithTag("Item"))
        {
            Destroy(item);
        }
        if (exitInstance != null)
            Destroy(exitInstance);
    }

}
