using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 60f;
    public float health = 60f;
    public float damage = 10f;

    public void TakeDamage(float amount)
    {
        health = Mathf.Max(0, health - Mathf.Abs(amount));
        if (health <= 0) Destroy(gameObject);
    }
}
