using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PPlayer2 : MonoBehaviour
{
    public int dmg;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth health = collision.gameObject.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(dmg);
            }

        }
        if (collision.gameObject.CompareTag("Boss"))
        {
            EnemyHealth health = collision.gameObject.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(dmg);
            }

        }

    }
}
