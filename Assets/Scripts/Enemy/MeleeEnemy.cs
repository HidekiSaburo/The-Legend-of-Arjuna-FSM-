using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
   [Header ("Attack Parameters")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;

    [Header("Collider Parameters")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;
    private float cooldownTimer = Mathf.Infinity;

    //[Header("Attack Sound")]
    //[SerializeField] private AudioClip attackSound;

    //References
    private Animator anim;
    private PlayerHealth playerHealth;
    private EnemyPatrol enemyPatrol;
     AudioManager audioManager;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        //Attack only when player in sight?
        Debug.Log(PlayerInSight());
        if (PlayerInSight())
        {
            if (cooldownTimer >= attackCooldown && playerHealth.currentHealth > 0)
            {
                cooldownTimer = 0;
                anim.SetTrigger("MelleAttack");
                //SoundManager.instance.PlaySound(attackSound);
                audioManager.PlaySFX(audioManager.ShowrdHit);
            }
        }

        AnimatorClipInfo[] clipInfo = anim.GetCurrentAnimatorClipInfo(0);

        if (clipInfo.Length > 0)
        {
            if (clipInfo[0].clip.name == "Hurt")
            {
                anim.SetTrigger("MelleAttack");
                Debug.Log("balik");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInSight();
    }

    private bool PlayerInSight()
    {
        Vector2 castDirection = Vector2.right * Mathf.Sign(transform.localScale.x); // Arah sesuai facing enemy

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center + (Vector3)castDirection * range, // Pusat deteksi
            new Vector2(boxCollider.bounds.size.x * 1.2f, boxCollider.bounds.size.y), // Lebar sedikit lebih besar
            0,
            castDirection, // Menggunakan arah musuh
            colliderDistance, // Jarak maksimum deteksi
            playerLayer // Layer player
        );

        if (hit.collider != null)
            playerHealth = hit.transform.GetComponent<PlayerHealth>();

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }

    private void DamagePlayer()
    {
        if (PlayerInSight())
            playerHealth.TakeDamage(damage);
    }
}
