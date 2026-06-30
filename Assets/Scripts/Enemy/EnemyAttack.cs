using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public GameObject attackObj1, attackObj2;
    public float projectileSpeed = 3f;
    private Coroutine attackCoroutine;

    public IEnumerator Attack1()
    {
        EnemyBehaviour behaviour = GetComponent<EnemyBehaviour>();

        Vector3 direction = (behaviour.player.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0, 0, angle);

        Vector3 spawnPos = transform.position + direction * 1f;

        GameObject attack = Instantiate(attackObj1, spawnPos, rot);

        // JADI ANAK ENEMY (ANTI NYANGKUT)
        attack.transform.SetParent(transform);

        // FAILSAFE: walaupun coroutine mati, hitbox tetap hancur
        Destroy(attack, 0.3f);

        yield return new WaitForSeconds(0.25f);

        if (attack != null)
            Destroy(attack);
    }

    public IEnumerator Attack2()
    {
        EnemyBehaviour behaviour = GetComponent<EnemyBehaviour>();
        Transform player = behaviour.player.transform;

        Vector2 direction = (player.position - transform.position).normalized;

        Vector3 spawnPos = transform.position + (Vector3)direction * 1f;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion spawnRot = Quaternion.Euler(0, 0, angle);

        GameObject projectile = Instantiate(attackObj2, spawnPos, spawnRot);

        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.velocity = direction * projectileSpeed;

        Destroy(projectile, 2f);

        yield return new WaitForSeconds(1.2f);
    }


    public IEnumerator BossAttack()
    {
        EnemyBehaviour behaviour = GetComponent<EnemyBehaviour>();
        Transform player = behaviour.player.transform;

        int burstCount = 3;          // jumlah tembakan
        float delay = 0.3f;          // jeda antar tembakan

        for (int i = 0; i < burstCount; i++)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            Quaternion rot = Quaternion.Euler(0, 0, angle);
            Vector3 spawnPos = transform.position + (Vector3)direction * 1f;

            GameObject projectile = Instantiate(attackObj2, spawnPos, rot);
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.velocity = direction * projectileSpeed;

            Destroy(projectile, 3f);

            yield return new WaitForSeconds(delay);
        }

        yield return new WaitForSeconds(1.5f); // cooldown boss
        behaviour.isAttacking = false;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}
