using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 5f;
    public float healthAmount;
    public int getScore = 10;
    public GameObject canvasHBar;
    public Image hBar;

    [Header("Boss Settings")]
    public bool isBoss = false;
    public float baseHealth = 5f;

    //public GameObject dropItemPrefab;

    private ItemDropper dropper;

    private void Start()
    {
        healthAmount = maxHealth;
        dropper = GetComponent<ItemDropper>();
    }

    public void TakeDamage(float damage)
    {
        healthAmount -= damage;
        hBar.fillAmount = healthAmount / maxHealth;

        if (healthAmount <= 0)
        {
            Die();
        }
    }

    public void SetBossHealth(float multiplier)
    {
        isBoss = true;

        maxHealth = baseHealth * multiplier;
        healthAmount = maxHealth;

        if (hBar != null)
            hBar.fillAmount = 1f;
    }

    private void Die()
    {

        if (dropper != null)
        {
            dropper.DropItem();
        }

        Debug.Log("Enemy Die() terpanggil: " + gameObject.name);

        if (isBoss)
        {
            Debug.Log("INI ADALAH BOSS");
            PLGAlgorithm plg = FindObjectOfType<PLGAlgorithm>();
            if (plg != null)
                plg.OnBossDefeated();
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 0.05f);
    }

    void LateUpdate()
    {
        Vector3 hPos = transform.position + Vector3.up * 1f;
        canvasHBar.transform.position = hPos;
        canvasHBar.transform.rotation = Quaternion.identity;
    }

    //private void DropItem()
    //{
    //    if (dropItemPrefab != null)
    //    {
    //        GameObject item = Instantiate(dropItemPrefab, transform.position, Quaternion.identity);

    //        ItemScore itemScore = item.GetComponent<ItemScore>();
    //        if (itemScore != null)
    //        {
    //            itemScore.value = 10;
    //        }
    //    }
    //}
}
