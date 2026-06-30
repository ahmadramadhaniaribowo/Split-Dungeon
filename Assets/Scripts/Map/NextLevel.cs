using UnityEngine;
using UnityEngine.Tilemaps;

public class NextLevel : MonoBehaviour
{
    private PLGAlgorithm dungeonGenerator;

    void Start()
    {
        dungeonGenerator = FindObjectOfType<PLGAlgorithm>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            // Tambah level
            dungeonGenerator.currentLevel++;

            // Tambah jumlah musuh tiap level baru
            dungeonGenerator.baseEnemyCount++;
            if (dungeonGenerator.currentLevel % 2 == 0)
            {
                dungeonGenerator.dungeonWidth += 5;
                dungeonGenerator.dungeonHeight += 5;
            }

            // cabang dungeon naik perlahan
            if (dungeonGenerator.currentLevel % 3 == 0)
            {
                dungeonGenerator.maxIterations++;
            }

            dungeonGenerator.BuildLevel();

            Debug.Log($"Stage baru dibuat! Level: {dungeonGenerator.currentLevel}, " +
                      $"Musuh: {dungeonGenerator.baseEnemyCount}");
        }
    }
}
