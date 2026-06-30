using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapVisualizers : MonoBehaviour
{
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;
    public TileBase floorTile;
    public TileBase wallTile;

    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPositions)
    {
        foreach (var pos in floorPositions)
        {
            PaintSingleTile(floorTilemap, floorTile, pos);
        }
    }

    public void PaintSingleTile(Tilemap tilemap, TileBase tile, Vector2Int position)
    {
        Vector3Int tilePos = new Vector3Int(position.x, position.y, 0);

        // Jika menggambar floor, pastikan wall dihapus
        if (tilemap == floorTilemap)
        {
            wallTilemap.SetTile(tilePos, null);
        }

        tilemap.SetTile(tilePos, tile);
    }

    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();
    }

    public void RefreshColliders()
    {
        var wallCollider = wallTilemap.GetComponent<TilemapCollider2D>();
        var composite = wallTilemap.GetComponent<CompositeCollider2D>();

        if (wallCollider != null) wallCollider.enabled = false;
        if (composite != null) composite.enabled = false;

        if (wallCollider != null) wallCollider.enabled = true;
        if (composite != null) composite.enabled = true;
    }

}
