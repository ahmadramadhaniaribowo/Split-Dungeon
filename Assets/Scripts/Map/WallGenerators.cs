using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallGenerators : MonoBehaviour
{
    private static readonly Vector2Int[] directions =
    {
        new Vector2Int(0,1), new Vector2Int(1,0), new Vector2Int(0,-1), new Vector2Int(-1,0),
        new Vector2Int(1,1), new Vector2Int(1,-1), new Vector2Int(-1,1), new Vector2Int(-1,-1)
    };

    public void CreateWalls(HashSet<Vector2Int> floorPositions, TilemapVisualizers visualizer)
    {
        HashSet<Vector2Int> wallPositions = new HashSet<Vector2Int>();

        foreach (var pos in floorPositions)
        {
            foreach (var dir in directions)
            {
                Vector2Int neigh = pos + dir;
                Vector3Int tilePos = new Vector3Int(neigh.x, neigh.y, 0);
                if (!visualizer.floorTilemap.HasTile(tilePos))
                {
                    wallPositions.Add(neigh);
                }
            }
        }

        foreach (var pos in wallPositions)
        {
            Vector3Int tilePos = new Vector3Int(pos.x, pos.y, 0);
            visualizer.floorTilemap.SetTile(tilePos, null);

            visualizer.PaintSingleTile(
                visualizer.wallTilemap,
                visualizer.wallTile,
                pos
            );
        }
    }
}
