using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graph
{
    private static List<Vector2Int> area4Directions = new List<Vector2Int>
    {
        new Vector2Int(0,1), //atas
        new Vector2Int(1,0), //kanan
        new Vector2Int(0,-1), //bawah
        new Vector2Int(-1,0), //kiri
    };

    private static List<Vector2Int> area8Directions = new List<Vector2Int>
    {
        new Vector2Int(0,1), //atas
        new Vector2Int(1,0), //kanan
        new Vector2Int(0,-1), //bawah
        new Vector2Int(-1,0), //kiri
        new Vector2Int(1,1),
        new Vector2Int(1,-1),
        new Vector2Int(-1,1),
        new Vector2Int(-1,-1),
    };

    List<Vector2Int> graph;

    public Graph(IEnumerable<Vector2Int> vertices)
    {
        graph = new List<Vector2Int>(vertices);
    }

    public List<Vector2Int> GetArea4Directions(Vector2Int startPos)
    {
        return GetArea(startPos, area4Directions);
    }

    public List<Vector2Int> GetArea8Directions(Vector2Int startPos)
    {
        return GetArea(startPos, area8Directions);
    }

    private List<Vector2Int> GetArea(Vector2Int startPos, List<Vector2Int> areaOffList)
    {
        List<Vector2Int> area = new List<Vector2Int>();
        foreach (var areaDirection in areaOffList)
        {
            Vector2Int potentialArea = startPos + areaDirection;
            if (graph.Contains(potentialArea))
            {
                area.Add(potentialArea);
            }
        }
        return area;
    }
}
