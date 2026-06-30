using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropper : MonoBehaviour
{
    [System.Serializable]
    public class LootItem
    {
        public GameObject prefab;
        [Range(0f, 1f)]
        public float chance;   // contoh 0.2f = 20%
    }

    public LootItem[] lootItems;

    public void DropItem()
    {
        float random = Random.value; // hasil 0 - 1
        float sum = 0f;

        foreach (var loot in lootItems)
        {
            sum += loot.chance;
            if (random <= sum)
            {
                Instantiate(loot.prefab, transform.position, Quaternion.identity);
                return;
            }
        }
    }
}
