using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PEnemy1 : MonoBehaviour
{
    public int baseDmg = 2;
    public float dmg;

    private void Awake()
    {
        dmg = baseDmg; // RESET setiap Play
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HealthManager health = collision.gameObject.GetComponent<HealthManager>();
            if (health != null)
            {
                health.TakeDamage(dmg);
            }
        }

    }

    private void OnDisable()
    {
        Destroy(gameObject);
    }
}
