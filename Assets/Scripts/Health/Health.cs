using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    public GameObject[] itemDrops;

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    private SpriteRenderer spriteRend;
    
    [Header("Component")]
    [SerializeField] private Behaviour[] components;
    private bool invulnerable;

    AudioManager audioManager;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void TakeDamage(float _damage)
    {
        if (invulnerable) return;
        Debug.Log($"Musuh terkena serangan, menerima damage: {_damage}");
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            if (anim != null)  // Tambahkan pengecekan anim
            {

                anim.SetTrigger("hurt");

                


            }
            StartCoroutine(Invunerability());
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Musuh mati, memanggil Die()");
        
        if (!dead)
        {
            if (anim != null) // Tambahkan pengecekan anim
            {
                anim.SetTrigger("die");
            }
            
            foreach (Behaviour component in components)
                component.enabled = false;
            
            dead = true;
            audioManager.PlaySFX(audioManager.death);
        }

        // Hapus skrip EnemyPatrol sebelum enemy dihancurkan
        EnemyPatrol patrol = GetComponent<EnemyPatrol>();
        if (patrol != null)
        {
            Destroy(patrol);
        }

        // Panggil UIManager untuk memberi tahu bahwa musuh telah terbunuh
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.EnemyKilled();
        }

        ItemDrop();

        // Matikan GameObject musuh
        Destroy(gameObject);
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }

   public void Respawn()
    {
        AddHealth(startingHealth);
        if (anim != null) // Tambahkan pengecekan anim
        {
            anim.ResetTrigger("die");
            anim.Play("IdlePlayer"); 
        }
        StartCoroutine(Invunerability());

        foreach (Behaviour component in components)
            component.enabled = true;
        dead = false;
    }

    private IEnumerator Invunerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(10, 11, true);
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
        }
        Physics2D.IgnoreLayerCollision(10, 11, false);
        invulnerable = false;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }

    // Item drop
    private void ItemDrop()
    {
        for (int i = 0; i < itemDrops.Length; i++)
        {
            Instantiate(itemDrops[i], transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        }
    }
}
