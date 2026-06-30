using System.Collections;
using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Player Settings")]
    [Tooltip("GameObject player akan dicari otomatis berdasarkan tag.")]
    public GameObject player;
    public float speed = 2f;
    public float detectionRange = 6f;
    public LayerMask wallLayer;

    [Header("Patrol Settings")]
    public float patrolRadius = 3f;
    public float waitTime = 1f;

    [Header("Chase Settings")]
    public float stopDistance = 0.5f;
    public float attackRange = 1.8f;
    public int enemyType = 1;

    [Header("Boss Settings")]
    public bool isBossRoom = false;
    public float bossHealth = 30f;
    public float bossDamage = 10f;
    //public float bossSpeed = 0.8f;

    private bool isChasing = false;
    private bool isWaiting = false;
    public bool isAttacking = false;
    private Vector2 patrolTarget;
    private Rigidbody2D rb;
    private EnemyAttack enemyAttack;
    private Vector3 originalScale;
    private bool wasChasing = false;
    private Vector2 lastPos;


    //baru
    public SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyAttack = GetComponent<EnemyAttack>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        FindPlayerSafely();
        SetNewPatrolTarget();
        originalScale = transform.localScale;

        if (isBossRoom)
            ApplyBossStats();

        lastPos = rb.position;


    }

    void Update()
    {
        if (isAttacking)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (player == null)
        {
            FindPlayerSafely();
            if (player == null) return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= detectionRange)
        {
            isChasing = true;
            wasChasing = true;

            if (distanceToPlayer <= attackRange && !isAttacking)
            {
                rb.velocity = Vector2.zero;
                StartCoroutine(AttackPlayer());
            }
        }
        else
        {
            isChasing = false;

            // baru saja keluar dari chase → reset patrol
            if (wasChasing)
            {
                rb.velocity = Vector2.zero;
                SetNewPatrolTarget();
            }

            wasChasing = false;
        }
    }

    void FixedUpdate()
    {
        if (isAttacking) return;

        if (isChasing && player != null)
            ChasePlayer();
        else
            Patrol();
    }


    void ChasePlayer()
    {
        
        rb.freezeRotation = true;


        Vector2 direction = ((Vector2)player.transform.position - rb.position).normalized;
        float distance = Vector2.Distance(rb.position, player.transform.position);

        if (distance > stopDistance)
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }
        else
        {
            rb.velocity = Vector2.zero;
        }

        if (direction.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (direction.x < 0)
        {

            spriteRenderer.flipX = true;

        }

    }


    void Patrol()
    {
        if (isWaiting) return;

        float distanceToTarget = Vector2.Distance(rb.position, patrolTarget);

        // STOP DULU kalau sudah dekat
        if (distanceToTarget < 0.4f)
        {
            isWaiting = true;
            rb.velocity = Vector2.zero;
            StartCoroutine(WaitAndSetNewTarget());
            return;
        }

        Vector2 direction = (patrolTarget - rb.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(rb.position, direction, 0.6f, wallLayer);

        if (hit.collider != null)
        {
            // BALIK ARAH 180 DERAJAT
            Vector2 bounceDir = -direction;

            patrolTarget = rb.position + bounceDir * 0.8f;
            patrolTarget += Random.insideUnitCircle * 0.5f;

            return;
        }

        if (Mathf.Abs(direction.x) > 0.05f)
            spriteRenderer.flipX = direction.x < 0;

        rb.MovePosition(rb.position + direction * (speed * 0.6f) * Time.fixedDeltaTime);
    }

    IEnumerator WaitAndSetNewTarget()
    {
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(waitTime);
        SetNewPatrolTarget();
        isWaiting = false;
    }

    //baru
    IEnumerator AttackPlayer()
    {
        if (isAttacking)
            yield break;

        isAttacking = true;

        switch (enemyType)
        {
            case 1:
                yield return enemyAttack.Attack1();
                break;

            case 2:
                yield return enemyAttack.Attack2();
                break;

            case 3:
                yield return enemyAttack.BossAttack();
                break;
        }

        // Cooldown antar serangan
        yield return new WaitForSeconds(0.5f);

        isAttacking = false;
    }

    private void OnDisable()
    {
        isAttacking = false;
    }

    void SetNewPatrolTarget()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomDirection = Random.insideUnitCircle.normalized * patrolRadius;
            Vector2 candidate = (Vector2)transform.position + randomDirection;

            // cek apakah posisi nabrak tembok/obstacle
            Collider2D hit = Physics2D.OverlapCircle(candidate, 0.2f, wallLayer);

            if (hit == null)
            {
                patrolTarget = candidate;
                return;
            }
        }

        // fallback jika gagal dapat posisi valid
        patrolTarget = transform.position;
    }

    void FindPlayerSafely()
    {
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null)
        {
            player = found;
        }
    }

    void ApplyBossStats()
    {
        attackRange *= 1.3f;
        detectionRange *= 1.5f;

        EnemyHealth hp = GetComponent<EnemyHealth>();
        if (hp != null)
            hp.maxHealth *= bossHealth;

        EnemyAttack atk = GetComponent<EnemyAttack>();
    }


}
