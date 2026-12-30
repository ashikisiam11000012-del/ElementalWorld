using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 25f;
    public float spinSpeed = 70f;

    void Update() { transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World); }

    void OnTriggerEnter(Collider other)
    {
        PlayerStats stats = other.GetComponentInParent<PlayerStats>();
        if (!stats) return;
        stats.Heal(healAmount);
        Destroy(gameObject);
    }
}
