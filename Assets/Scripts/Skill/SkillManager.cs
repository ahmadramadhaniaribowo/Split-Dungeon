using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
     
public class SkillManager : MonoBehaviour
{
    public GameObject fireballPrefab;
    public GameObject lightningPrefab;
    public GameObject areaPrefab;

    public float spawnDistance = 1f;  // jarak spawn dari player
    public float fireballSpeed = 8f;  // kecepatan projectile
    public float lifeTime = 4f;       // auto destroy


   /* public float lightningRange = 4f;*/   // radius cek musuh
    public float lightningYOffset = 0.5f; // posisi petir sedikit di atas musuh

    public float areaDuration = 3f;
    public float radius = 2f;
    public bool areaFollowsPlayer = true;



    public void UseFireball()
    {
        if (fireballPrefab == null)
        {
            Debug.LogWarning("fireballPrefab belum di-set!");
            return;
        }

        // 1) Dapatkan posisi mouse di world
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        // 2) Hitung arah dari player ke mouse
        Vector3 origin = transform.position;
        Vector3 direction = (mousePos - origin).normalized;
        if (direction == Vector3.zero) direction = transform.right; // fallback

        // 3) Tentukan posisi spawn 1f di depan player berdasarkan arah
        Vector3 spawnPos = origin + direction * spawnDistance;

        // 4) Hitung rotasi agar fireball menghadap arah (asumsi sprite/forward = +X)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);

        // 5) Instantiate dan berikan velocity
        GameObject fireball = Instantiate(fireballPrefab, spawnPos, rot);
        Rigidbody2D rb = fireball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = (Vector2)(direction * fireballSpeed);
        }
        else
        {
            Debug.LogWarning("Prefab fireball tidak punya Rigidbody2D — tidak dapat memberi velocity.");
        }

        // 6) Auto destroy
        Destroy(fireball, lifeTime);
    }


    public void UseLightning()
    {

        if (lightningPrefab == null)
        {
            Debug.LogWarning("lightningPrefab belum di-set!");
            return;
        }

        // --- 1. Ambil posisi mouse di world ---
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f; // wajib untuk game 2D

        // --- 2. Spawn lightning sedikit di atas posisi mouse (opsional) ---
        Vector3 spawnPos = mousePos + new Vector3(0, lightningYOffset, 0);

        GameObject lightning = Instantiate(lightningPrefab, spawnPos, Quaternion.identity);
        Destroy(lightning, lifeTime);
    }

}
