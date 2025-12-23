using System.Collections;
using UnityEngine;

public class PowerUpEffect : MonoBehaviour
{
    private PlayerAttack playerAttack;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    // ✅ Ini adalah satu-satunya metode ActivatePowerUp (Hapus duplikat!)
    public void ActivatePowerUp(ItemCollectible.PowerUpType powerUpType, float duration)
    {
        switch (powerUpType)
        {
            case ItemCollectible.PowerUpType.Range:
                StartCoroutine(IncreaseRange(duration));
                BuffUIManager.instance.ShowBuff("Buff: Range Meningkat!", duration);
                break;
            case ItemCollectible.PowerUpType.Damage:
                StartCoroutine(IncreaseDamage(duration));
                BuffUIManager.instance.ShowBuff("Buff: Damage Meningkat!", duration);
                break;
            case ItemCollectible.PowerUpType.Health:
                IncreaseHealth();
                BuffUIManager.instance.ShowBuff("Buff: Health Bertambah!", 2f);
                break;
        }
    }

    private IEnumerator IncreaseRange(float duration)
    {
        Debug.Log("Power-up: Range meningkat!");
        foreach (GameObject fireball in playerAttack.fireballs)
        {
            fireball.GetComponent<Projectile>().maxDistance *= 7;
        }
        yield return new WaitForSeconds(duration);

        foreach (GameObject fireball in playerAttack.fireballs)
        {
            fireball.GetComponent<Projectile>().maxDistance /= 7;
        }
        Debug.Log("Power-up: Range kembali normal.");
    }

    private IEnumerator IncreaseDamage(float duration)
    {
        Debug.Log("Power-up: Damage meningkat!");
        foreach (GameObject fireball in playerAttack.fireballs)
        {
            fireball.GetComponent<Projectile>().Damage *= 2;
        }
        yield return new WaitForSeconds(duration);

        foreach (GameObject fireball in playerAttack.fireballs)
        {
            fireball.GetComponent<Projectile>().Damage /= 2;
        }
        Debug.Log("Power-up: Damage kembali normal.");
    }

    private void IncreaseHealth()
    {
        Debug.Log("Power-up: Health meningkat!");
        playerHealth.AddHealth(1);
    }
}
