using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth = 100f;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("iFrames (Hurt)")]
    [SerializeField] private float iFramesDuration = 0.5f;
    [SerializeField] private int numberOfFlashes = 3;
    private SpriteRenderer spriteRend;

    [Header("Components To Disable On Death")]
    [SerializeField] private Behaviour[] components;

    private bool invulnerable;
    private AudioManager audioManager;
    public Healtbar healtBar;
    public RangedBoss rangedBoss;
    public float originalAttackCooldown;

    [Header("Dodge / Evade Settings")]
    [Tooltip("Peluang boss menghindar serangan (0 = tidak pernah, 1 = selalu dodge)")]
    [Range(0f, 1f)] 
    public float dodgeChance = 0.3f;

    [Tooltip("Lama kebal saat dodge (detik)")]
    [SerializeField] private float dodgeDuration = 0.4f;

    [Tooltip("Prefab teks 'DODGE' yang akan muncul di atas boss")]
    public GameObject dodgeTextPrefab;

    [Tooltip("Offset posisi teks dari posisi boss")]
    public Vector3 dodgeTextOffset = new Vector3(0f, 1.5f, 0f);

    // Flag agar warning / ultimate tidak dipanggil berkali-kali
    private bool ultimateWarningTriggered = false;   // untuk HP <= 40%
    private bool ultimateTriggered        = false;   // untuk HP <= 30%

    private void Awake()
    {
        currentHealth = startingHealth;
        anim       = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        healtBar   = FindObjectOfType<Healtbar>();
        rangedBoss = GetComponentInChildren<RangedBoss>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

        if (healtBar != null)
            healtBar.Bar(currentHealth);

        if (rangedBoss != null)
            originalAttackCooldown = rangedBoss.attackCooldown;
    }

    public void TakeDamage(float damage)
    {
        if (invulnerable || dead) 
            return;

        // === 1. Coba DODGE dulu ===
        if (Random.value < dodgeChance)
        {
            if (anim != null)
                anim.SetTrigger("evade");

            ShowDodgeText();
            StartCoroutine(DodgeInvulnerability());
            Debug.Log("Boss menghindar serangan (DODGE)!");
            return; // tidak kena damage
        }

        // === 2. Benar-benar kena damage ===
        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, startingHealth);

        // Hitung persentase HP (0–1)
        float hpPercent = currentHealth / startingHealth;

        // HP <= 40% dan > 30% → warning Ultimate
        if (!ultimateWarningTriggered && hpPercent <= 0.4f && hpPercent > 0.3f && rangedBoss != null)
        {
            ultimateWarningTriggered = true;
            rangedBoss.ShowUltimateWarning();
        }

        // HP <= 30% → aktifkan Ultimate (5 detik)
        if (!ultimateTriggered && hpPercent <= 0.3f && rangedBoss != null)
        {
            ultimateTriggered = true;
            rangedBoss.ActivateUltimate();
        }

        if (healtBar != null)
            healtBar.Bar(currentHealth);

        if (currentHealth > 0f)
        {
            if (anim != null)
                anim.SetTrigger("hurt");

            StartCoroutine(Invulnerability());
            ReduceCooldownOnHit();
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        if (!dead)
        {
            if (anim != null)
                anim.SetTrigger("die");

            foreach (Behaviour component in components)
            {
                if (component != null)
                    component.enabled = false;
            }

            dead = true;

            if (audioManager != null)
                audioManager.PlaySFX(audioManager.death);
        }

        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
            uiManager.EnemyKilled();

        gameObject.SetActive(false);
    }

    public void AddHealth(float value)
    {
        currentHealth = Mathf.Clamp(currentHealth + value, 0f, startingHealth);
        if (healtBar != null)
            healtBar.Bar(currentHealth);
    }

    public void Respawn()
    {
        currentHealth = startingHealth;
        dead = false;

        if (anim != null)
        {
            anim.ResetTrigger("die");
            anim.Play("IdlePlayer");
        }

        StartCoroutine(Invulnerability());

        foreach (Behaviour component in components)
        {
            if (component != null)
                component.enabled = true;
        }

        if (healtBar != null)
            healtBar.Bar(currentHealth);

        // reset flag ultimate
        ultimateWarningTriggered = false;
        ultimateTriggered        = false;
    }

    private IEnumerator Invulnerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(10, 11, true);

        for (int i = 0; i < numberOfFlashes; i++)
        {
            if (spriteRend != null)
                spriteRend.color = new Color(1, 0, 0, 0.5f);

            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));

            if (spriteRend != null)
                spriteRend.color = Color.white;

            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
        }

        Physics2D.IgnoreLayerCollision(10, 11, false);
        invulnerable = false;
    }

    private IEnumerator DodgeInvulnerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(10, 11, true);

        yield return new WaitForSeconds(dodgeDuration);

        Physics2D.IgnoreLayerCollision(10, 11, false);
        invulnerable = false;
    }

    private void ShowDodgeText()
    {
        if (dodgeTextPrefab == null)
        {
            Debug.LogWarning("BossHealth: dodgeTextPrefab belum di-assign.");
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("BossHealth: Canvas tidak ditemukan, tidak bisa spawn teks Dodge.");
            return;
        }

        GameObject dodgeObj = Instantiate(dodgeTextPrefab, canvas.transform);
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + dodgeTextOffset);
        dodgeObj.transform.position = screenPos;
    }

    public void ReduceCooldownOnHit()
    {
        if (invulnerable || rangedBoss == null)
            return;

        if (rangedBoss.attackCooldown > 0f)
        {
            rangedBoss.attackCooldown *= 0.5f;
            StartCoroutine(TemporarilyIncreaseCooldown());
        }
    }

    private IEnumerator TemporarilyIncreaseCooldown()
    {
        yield return new WaitForSeconds(5f);

        if (rangedBoss != null)
            rangedBoss.attackCooldown = originalAttackCooldown;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
