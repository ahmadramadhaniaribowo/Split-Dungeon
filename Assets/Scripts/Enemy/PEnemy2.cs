using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PEnemy2 : MonoBehaviour
{
    [Header("Damage")]
    public float baseDmg = 3f;

    [Header("Lifetime")]
    public float lifeTime = 3f;

    [Header("Collision")]
    public LayerMask wallLayer;

    private bool hasHit = false;

    public float dmg;

    private void Awake()
    {
        dmg = baseDmg;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        // Abaikan enemy & boss SEPENUHNYA
        if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
            return;

        int otherLayer = other.gameObject.layer;

        // Wall
        if (((1 << otherLayer) & wallLayer) != 0)
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        // Player
        if (other.CompareTag("Player"))
        {
            hasHit = true;

            HealthManager health = other.GetComponent<HealthManager>();
            if (health != null)
                health.TakeDamage(dmg);

            Destroy(gameObject);
        }
    }

    IEnumerator DestroyAfterHit()
    {
        yield return new WaitForSeconds(0.05f);
        Destroy(gameObject);
    }

}
