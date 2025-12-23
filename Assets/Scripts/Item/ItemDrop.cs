using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    private Rigidbody2D itemRb;
    public float dropForce = 5;
    void Start()
    {
        itemRb = GetComponent<Rigidbody2D>();
        itemRb.gravityScale = 0; // Menonaktifkan gravitasi
        itemRb.AddForce(Vector2.up * dropForce, ForceMode2D.Impulse);

        // Setelah 0.2 detik, hentikan gerakan ke atas
        Invoke(nameof(StopVerticalMovement), 0.2f);
    }

    void StopVerticalMovement()
    {
        itemRb.velocity = new Vector2(itemRb.velocity.x, 0); // Hentikan gerakan vertikal
    }

}
