using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public string itemName;
    public string displayName;
    public Sprite icon;
    public int quantity = 1;
    private int armorValue = 15;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        string shownName = string.IsNullOrEmpty(displayName) ? itemName : displayName;

        // ARMOR
        if (itemName == "HeadArmor")
        {
            ArmorManager armor = FindObjectOfType<ArmorManager>();
            if (armor != null)
                armor.AddArmor(armorValue);

            ShowNotif(shownName);
            Destroy(gameObject);
            return;
        }

        // MELEE WEAPON
        if (itemName == "SwordItem")
        {
            CharacterAttack atk = other.GetComponent<CharacterAttack>();
            if (atk != null)
            {
                atk.punchDmg += 2;
                atk.UpdateStatUI();
            }
            ShowNotif(shownName);
            Destroy(gameObject);
            return;
        }

        // RANGE WEAPON
        if (itemName == "BowItem")
        {
            CharacterAttack atk = other.GetComponent<CharacterAttack>();
            if (atk != null)
            {
                atk.rangeDmg += 2;
                atk.UpdateStatUI();
            }

            ShowNotif(shownName);
            Destroy(gameObject);
            return;
        }

        // ITEM INVENTORY (HOTBAR)
        HotbarManager hotbar = FindObjectOfType<HotbarManager>();
        if (hotbar != null)
        {
            Item newItem = new Item(itemName, icon, quantity);
            bool added = hotbar.AddItemToEmptySlot(newItem);

            if (added)
            {
                ShowNotif($"{shownName}");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("Hotbar penuh!");
            }
        }
    }

    void ShowNotif(string text)
    {
        if (PickupNotification.instance != null)
        {
            PickupNotification.instance.Show($"Mendapatkan {text}");
        }
    }
}
