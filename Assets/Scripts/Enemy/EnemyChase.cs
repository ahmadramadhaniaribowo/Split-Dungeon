using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyChase : MonoBehaviour
{
    public GameObject player; 
    public float speed; 
    public float gap; 
    private float distance; 
    public int enemyType = 1; //jenis musuhe
    public bool isAttack;

    void Start()
    {
        isAttack = false; 
        if (player == null) 
        { player = GameObject.FindGameObjectWithTag("Player"); 
            if (player == null) 
            { 
                Debug.LogWarning("Player belum ditemukan! Pastikan Player memiliki tag 'Player'."); 
            } 
        }
    }

    void Update()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player"); 
            if (player == null) return;
            
        } 
        distance = Vector2.Distance(transform.position, player.transform.position); 
        Vector2 dir = player.transform.position - transform.position; dir.Normalize(); 
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; 
        float stopDistance = (enemyType == 1) ? 1.5f : 5f; //buat milih jarak enemy

        if (distance < gap)
        {
            if (distance > stopDistance)
            {
                transform.position = Vector2.MoveTowards(this.transform.position, player.transform.position, speed * Time.deltaTime);
                transform.rotation = Quaternion.Euler(Vector3.forward * (angle - 90f));

            }
            else
            {
                if (!isAttack)
                {
                    if (enemyType == 1)
                    {
                        Debug.Log("mele nyerang");
                        isAttack = true;

                        StartCoroutine(gameObject.GetComponent<EnemyAttack>().Attack1());
                    }
                    else if (enemyType == 2)
                    {
                        Debug.Log("range nyerang");
                        isAttack = true;
                        StartCoroutine(gameObject.GetComponent<EnemyAttack>().Attack2());
                    }
                }
            }
        }
    }
}