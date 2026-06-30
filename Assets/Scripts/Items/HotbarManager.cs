using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotbarManager : MonoBehaviour
{
    public Hotbar[] slots; // isi di inspector
    public int selectedIndex = -1;
    public Color selectedColor = Color.yellow;
    public Color normalColor = Color.white;



    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                HandleHotbarInput(i);
            }
        }
    }


    void HandleHotbarInput(int index)
    {
        selectedIndex = index;

        var slot = slots[index];
        if (slot != null)
        {
            Debug.Log($"Menjalankan UseItem langsung di slot {index + 1}");
            slot.UseItem();
        }
        else
        {
            Debug.Log("Slot kosong!");
        }
    }
    void UpdateSelect()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue; // safety check

            Image slotImage = slots[i].GetComponent<Image>();
            if (slotImage != null)
                slotImage.color = (i == selectedIndex) ? selectedColor : normalColor;
        }
    }

    public void AddItemToSlot(int index, Item item)
    {
        if (index >= 0 && index < slots.Length)
            slots[index].SetItem(item);
    }

    public bool AddItemToEmptySlot(Item item)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            Item current = slots[i].GetItem();
            if (current == null)
            {
                slots[i].SetItem(item);
                return true;
            }
        }
        return false; // hotbar penuh
    }

}
