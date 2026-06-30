using UnityEngine;

public class BSPLeaf
{
    public RectInt area;
    public BSPLeaf leftChild;
    public BSPLeaf rightChild;
    public RectInt room; // ruang di dalam leaf
    public Vector2Int roomCenter;

    public BSPLeaf(RectInt area)
    {
        this.area = area;
    }

    // leaf dibagi jadi dua child
    public bool Split(int minLeafSize)
    {
        if (leftChild != null || rightChild != null) return false;

        bool splitH = Random.value > 0.5f;

        if (area.width > area.height && (float)area.width / area.height >= 1.25f)
            splitH = false;
        else if (area.height > area.width && (float)area.height / area.width >= 1.25f)
            splitH = true;

        int max = (splitH ? area.height : area.width) - minLeafSize;
        if (max <= minLeafSize) return false;

        int split = Random.Range(minLeafSize, max);

        if (splitH)
        {
            leftChild = new BSPLeaf(new RectInt(area.x, area.y, area.width, split));
            rightChild = new BSPLeaf(new RectInt(area.x, area.y + split, area.width, area.height - split));
        }
        else
        {
            leftChild = new BSPLeaf(new RectInt(area.x, area.y, split, area.height));
            rightChild = new BSPLeaf(new RectInt(area.x + split, area.y, area.width - split, area.height));
        }

        return true;
    }

    public void CreateRoom(int minRoomSize)
    {
        if (leftChild != null || rightChild != null)
        {
            if (leftChild != null) leftChild.CreateRoom(minRoomSize);
            if (rightChild != null) rightChild.CreateRoom(minRoomSize);
        }
        else
        {
            int roomWidth = Random.Range(minRoomSize, area.width);
            int roomHeight = Random.Range(minRoomSize, area.height);

            int roomX = area.x + Random.Range(0, area.width - roomWidth);
            int roomY = area.y + Random.Range(0, area.height - roomHeight);

            room = new RectInt(roomX, roomY, roomWidth, roomHeight);
            roomCenter = new Vector2Int(room.x + room.width / 2, room.y + room.height / 2);
        }
    }
}
