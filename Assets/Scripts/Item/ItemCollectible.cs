using UnityEngine;

public class ItemCollectible : MonoBehaviour
{
    public enum PowerUpType { Range, Damage, Health }
    public PowerUpType powerUpType;
    
    public float effectDuration = 8f; // Default waktu efek power-up

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Pastikan player yang mengambil item
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                PowerUpEffect powerUpEffect = player.GetComponent<PowerUpEffect>();

                if (powerUpEffect != null)
                {
                    powerUpEffect.ActivatePowerUp(powerUpType, effectDuration);
                }

                Destroy(gameObject); // Hancurkan item setelah diambil
            }
        }
    }
}
