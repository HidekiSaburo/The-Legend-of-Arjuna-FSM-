using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float baseDamage = 1f;
    public float Damage = 1f;
    private float currentDamage;
    public float maxDistance = 7f;
    private float direction;
    private bool hit;
    private float lifetime;
    private Vector2 startPosition; 

    private Animator anim;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        currentDamage = baseDamage;
    }

    private void OnEnable()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (hit) return;

        float movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0, 0);

        if (Vector2.Distance(startPosition, transform.position) >= maxDistance)
        {
            Deactivate();
        }

        lifetime += Time.deltaTime;
        if (lifetime > 2) Deactivate();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hit) return;

        hit = true;
        boxCollider.enabled = false;

        Health enemyHealth = collision.GetComponent<Health>();
        BossHealth bossHealth = collision.GetComponent<BossHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(Damage);

            Deactivate();
        }

        if (bossHealth != null)
        {
            bossHealth.TakeDamage(Damage);
            Deactivate();
        }

        Deactivate();
        Debug.Log($"Fireball mengenai: {collision.gameObject.name}");
    }

    public void SetDirection(float _direction)
    {
        lifetime = 0;
        direction = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != _direction)
            localScaleX = -localScaleX;

        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
        startPosition = transform.position;
    }

    public void ExtendRange(float multiplier)
    {
        maxDistance *= multiplier;
    }

    public void IncreaseDamage(float multiplier)
    {
        currentDamage *= multiplier;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
