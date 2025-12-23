using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private bool isPatrol;
    [SerializeField] private float areaPatrolTime = 5f;
    private float timePatrol;

    [Header("Patrol Points")]
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform rightEdge;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;

    [Header("Player Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float chaseRange = 3f; // jarak di mana player dianggap terlihat

    [Header("Movement parameters")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 3.5f; // kecepatan ketika mengejar
    private Vector3 initScale;
    private bool movingLeft;
    private bool isChasing;

    [Header("Idle Behaviour")]
    [SerializeField] private float idleDuration = 1f;
    private float idleTimer;

    [Header("Enemy Animator")]
    [SerializeField] private Animator anim;

    private void Awake()
    {
        initScale = enemy.localScale;
    }

    private void OnDisable()
    {
        if (anim != null)
        {
            anim.SetBool("moving", false);
        }
    }

    private void Update()
    {
        if (enemy == null || player == null) return;

        // 1. Deteksi apakah player dekat
        float distanceToPlayer = Vector2.Distance(enemy.position, player.position);
        bool playerInSight = distanceToPlayer <= chaseRange;

        if (playerInSight)
        {
            isChasing = true;
        }
        else if (isChasing && distanceToPlayer > chaseRange * 1.5f)
        {
            // keluar dari mode kejar kalau player sudah terlalu jauh
            isChasing = false;
        }

        // 2. Tentukan mode: Chase atau Patrol
        if (isChasing)
        {
            isPatrol = false;
            timePatrol = 0f;
            ChasePlayer();
        }
        else
        {
            isPatrol = true;
            Patrol();
        }

        if(isPatrol)
        {
            timePatrol += Time.deltaTime;
            if(timePatrol > areaPatrolTime)
            {
                timePatrol = 0f;
                movingLeft = !movingLeft;
            }
        }
    }

    // Fungsi patroli normal
    private void Patrol()
    {
        if (movingLeft)
        {
            if (enemy.position.x >= leftEdge.position.x)
                MoveInDirection(-1, patrolSpeed);
            else
                DirectionChange();
        }
        else
        {
            if (enemy.position.x <= rightEdge.position.x)
                MoveInDirection(1, patrolSpeed);
            else
                DirectionChange();
        }
    }

    // Fungsi mengejar player
    private void ChasePlayer()
    {
        if (anim != null)
            anim.SetBool("moving", true);

        // Tentukan arah ke player
        float direction = player.position.x < enemy.position.x ? -1 : 1;

        // Balikkan arah sprite
        enemy.localScale = new Vector3(Mathf.Abs(initScale.x) * direction, initScale.y, initScale.z);

        // Gerakkan musuh ke arah player
        enemy.position = new Vector3(
            enemy.position.x + Time.deltaTime * direction * chaseSpeed,
            enemy.position.y,
            enemy.position.z
        );
    }

    private void DirectionChange()
    {
        if (enemy == null) return;

        if (anim != null)
            anim.SetBool("moving", false);

        idleTimer += Time.deltaTime;

        if (idleTimer > idleDuration)
        {
            movingLeft = !movingLeft;
            idleTimer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Wall"))
        {
            DirectionChange();
        }
    }

    private void MoveInDirection(int _direction, float speed)
    {
        if (enemy == null) return;

        idleTimer = 0;
        if (anim != null)
            anim.SetBool("moving", true);

        enemy.localScale = new Vector3(Mathf.Abs(initScale.x) * _direction, initScale.y, initScale.z);

        /*enemy.position = new Vector3(
            enemy.position.x + Time.deltaTime * _direction * speed,
            enemy.position.y,
            enemy.position.z
        );*/
        float modifier = _direction * speed * Time.deltaTime;
        transform.position = new Vector3(transform.position.x + modifier, transform.position.y, transform.position.z);
    }

    // Tambahan debug agar kelihatan radius chase di Scene view
    private void OnDrawGizmosSelected()
    {
        if (enemy == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(enemy.position, chaseRange);
    }
}