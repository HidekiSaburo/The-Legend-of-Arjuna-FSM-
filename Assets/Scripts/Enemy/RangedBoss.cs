using UnityEngine;
using TMPro;   // untuk TextMeshProUGUI

public class RangedBoss : MonoBehaviour
{
    [Header("Attack Parameters")]
    public float attackCooldown = 1f;
    public float cooldownTimer = Mathf.Infinity;
    [SerializeField] private float range;
    [SerializeField] private int damage;

    [Header("Ranged Attack")]
    [SerializeField] private Transform firepoint;
    [SerializeField] private GameObject[] fireballs;

    [Header("Collider Parameters")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;

    [Header("Ultimate Settings")]
    [Tooltip("True kalau sedang mode ultimate.")]
    public bool isInUltimateMode = false;

    [Tooltip("Durasi ultimate aktif (detik).")]
    public float ultimateDuration = 5f;
    private float ultimateTimer = 0f;

    [Tooltip("Cooldown serangan saat ultimate (lebih kecil = lebih cepat).")]
    public float ultimateAttackCooldown = 0.3f;

    [Tooltip("Jumlah peluru per serangan ketika ultimate.")]
    public int ultimateProjectiles = 5;

    [Tooltip("Jarak vertikal antar peluru ketika ultimate.")]
    public float ultimateSpreadY = 0.25f;

    [Tooltip("Teks UI untuk info ultimate (drag TextMeshProUGUI di Canvas).")]
    public TextMeshProUGUI ultimateText;

    [HideInInspector] public bool ultimateWarningShown = false;

    [HideInInspector] public BossStateMachine StateMachine;
    [HideInInspector] public BossIdleState   IdleState;
    [HideInInspector] public BossPatrolState PatrolState;
    [HideInInspector] public BossAttackState AttackState;
    [HideInInspector] public BossDefendState DefendState;
    [HideInInspector] public BossDeathState  DeathState;

    public BossHealth bossHealth;
    public EnemyPatrol enemyPatrol;
    public Animator anim;
    private PlayerHealth playerHealth;
    private AudioManager audioManager;

    private void Awake()
    {
        anim        = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
        bossHealth  = GetComponentInParent<BossHealth>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        StateMachine = new BossStateMachine();
        IdleState    = new BossIdleState(this, StateMachine);
        PatrolState  = new BossPatrolState(this, StateMachine);
        AttackState  = new BossAttackState(this, StateMachine);
        DefendState  = new BossDefendState(this, StateMachine);
        DeathState   = new BossDeathState(this, StateMachine);
    }

    private void Start()
    {
        StateMachine.Initialize(IdleState);

        if (ultimateText != null)
            ultimateText.gameObject.SetActive(false);
    }

    private void Update()
    {
        StateMachine.CurrentState.HandleInput();
        StateMachine.CurrentState.LogicUpdate();

        // handle timer ultimate
        if (isInUltimateMode)
        {
            ultimateTimer -= Time.deltaTime;
            if (ultimateTimer <= 0f)
            {
                DeactivateUltimate();
            }
        }
    }

    private void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }

    public bool PlayerInSight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0, Vector2.left, 0, playerLayer);

        if (hit.collider != null)
            playerHealth = hit.transform.GetComponent<PlayerHealth>();

        return hit.collider != null;
    }

    /// <summary>
    /// Dipanggil dari Animation Event pada animasi menyerang.
    /// </summary>
    public void RangedAttack()
    {
        cooldownTimer = 0f;

        if (audioManager != null)
            audioManager.PlaySFX(audioManager.bullet);

        if (!isInUltimateMode)
        {
            // Serangan normal: 1 peluru
            int index = FindFireball();
            fireballs[index].transform.position = firepoint.position;
            fireballs[index].GetComponent<EnemyProjectile>().ActivateProjectile();
        }
        else
        {
            // Serangan ultimate: beberapa peluru (hujan panah)
            float mid = (ultimateProjectiles - 1) / 2f;

            for (int i = 0; i < ultimateProjectiles; i++)
            {
                int index = FindFireball();
                float offsetY = (i - mid) * ultimateSpreadY;

                Vector3 spawnPos = firepoint.position + new Vector3(0f, offsetY, 0f);
                fireballs[index].transform.position = spawnPos;
                fireballs[index].GetComponent<EnemyProjectile>().ActivateProjectile();
            }
        }
    }

    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }

    // ========== ULTIMATE CONTROL ==========

    /// <summary>
    /// Dipanggil BossHealth saat HP boss < 40% (belum ultimate).
    /// </summary>
    public void ShowUltimateWarning()
    {
        if (ultimateText == null) return;

        ultimateWarningShown = true;
        ultimateText.gameObject.SetActive(true);
        ultimateText.text = "ULTIMATE WILL BE ACTIVE";
    }

    /// <summary>
    /// Aktifkan ultimate (5 detik).
    /// </summary>
    public void ActivateUltimate()
    {
        if (isInUltimateMode) return;

        isInUltimateMode = true;
        ultimateTimer = ultimateDuration;

        Debug.Log("🔥 BOSS ULTIMATE MODE ON!");

        if (ultimateText != null)
        {
            ultimateText.gameObject.SetActive(true);
            ultimateText.text = "ULTIMATE BOSS MODE";
        }
    }

    public void DeactivateUltimate()
    {
        if (!isInUltimateMode) return;

        isInUltimateMode = false;
        Debug.Log("❄ BOSS Ultimate Mode OFF!");

        if (ultimateText != null)
            ultimateText.gameObject.SetActive(false);
    }
}
