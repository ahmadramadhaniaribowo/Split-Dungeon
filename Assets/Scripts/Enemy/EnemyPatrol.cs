using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float patrolWaitTime = 1.5f;
    public float detectionRange = 6f;

    [Header("References")]
    public LayerMask wallLayer;
    public GameObject player;

    private Rigidbody2D rb;
    private Vector2 targetPoint;
    private bool isWaiting = false;
    private bool isChasing = false;
    private RectInt roomBounds;
    private bool hasRoom = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");

        PickNewTarget();
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.transform.position);
        isChasing = dist <= detectionRange;

        if (isChasing)
            ChasePlayer();
        else
            Patrol();
    }

    void Patrol()
    {
        if (isWaiting) return;

        Vector2 direction = (targetPoint - (Vector2)transform.position).normalized;

        // Cegah menabrak tembok tilemap
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, 0.6f, wallLayer);
        if (hit.collider != null)
        {
            PickNewTarget();
            return;
        }

        rb.MovePosition(rb.position + direction * patrolSpeed * Time.deltaTime);

        // Kalau sudah dekat target, pilih titik baru
        if (Vector2.Distance(transform.position, targetPoint) < 0.3f)
        {
            StartCoroutine(WaitBeforeNextMove());
        }

        //RotateTowards(direction);
    }

    void ChasePlayer()
    {
        Vector2 dir = (player.transform.position - transform.position).normalized;

        // Cegah menabrak dinding
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, 0.6f, wallLayer);
        if (hit.collider == null)
        {
            rb.MovePosition(rb.position + dir * chaseSpeed * Time.deltaTime);
            //RotateTowards(dir);
        }
        else
        {
            // Jika terhalang, kembali patrol
            isChasing = false;
            PickNewTarget();
        }
    }

    IEnumerator WaitBeforeNextMove()
    {
        isWaiting = true;
        yield return new WaitForSeconds(patrolWaitTime);
        PickNewTarget();
        isWaiting = false;
    }

    void PickNewTarget()
    {
        if (hasRoom)
        {
            float x = Random.Range(roomBounds.xMin + 1f, roomBounds.xMax - 1f);
            float y = Random.Range(roomBounds.yMin + 1f, roomBounds.yMax - 1f);
            targetPoint = new Vector2(x, y);
        }
        else
        {
            targetPoint = (Vector2)transform.position + Random.insideUnitCircle * 3f;
        }
    }

    public void SetRoomBounds(RectInt room)
    {
        roomBounds = room;
        hasRoom = true;
    }
}
