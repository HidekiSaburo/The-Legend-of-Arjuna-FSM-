using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public float lifetime = 0.6f;
    public float floatSpeed = 1f;

    void Update()
    {
        // gerak naik
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
            Destroy(gameObject);
    }
}
