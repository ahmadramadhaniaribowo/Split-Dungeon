using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Lifetime")]
    public float lifeTime = 3f;

    [Header("Collision")]
    public LayerMask wallLayer;
    public LayerMask playerLayer;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        int otherLayer = other.gameObject.layer;

        // Kena tembok
        if (((1 << otherLayer) & wallLayer) != 0)
        {
            Destroy(gameObject);
            return;
        }

        // Kena player
        if (((1 << otherLayer) & playerLayer) != 0)
        {
            Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            return;
        }
        else if (other.CompareTag("Boss"))
        {
            Destroy(gameObject);
            return;
        }
    }
}
