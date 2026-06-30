using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Hotbar : MonoBehaviour
{
    public Image iconImage;
    

    private Item currentItem;

    SkillManager skillManager;

    private void Start()
    {
    }

    public void SetItem(Item item)
    {
        currentItem = item;

        if (item != null)
        {
            iconImage.sprite = item.icon;
            iconImage.color = Color.white;
        }
        else
        {
            currentItem = null;
            iconImage.sprite = null;
            iconImage.color = new Color(1, 1, 1, 0); // invisible tanpa gray
        }
    }

    public Item GetItem() => currentItem;

    public void UseItem()
    {
        if (currentItem == null) return;

        // --- Skill Fireball ---
        if (currentItem.itemName == "ScrollFireball")
        {
            skillManager = GameObject.Find("Player(Clone)").GetComponent<SkillManager>();

            skillManager.UseFireball();
        }
        else if (currentItem.itemName == "ScrollLightning")
        {
            skillManager = GameObject.Find("Player(Clone)").GetComponent<SkillManager>();

            skillManager.UseLightning();
        }

        // Cari HealthManager
        HealthManager playerHealth = FindObjectOfType<HealthManager>();
        if (playerHealth != null)
        {
            if (currentItem.itemName == "HealthPotion")
            {
                FindObjectOfType<HealthManager>().Heal(15);
            }
        }


        // Kurangi quantity
        currentItem.quantity--;
        if (currentItem.quantity <= 0)
        {
            Debug.Log("[Hotbar] Item habis, hapus dari slot.");
            currentItem = null;
            iconImage.sprite = null;
        }
    }




}
