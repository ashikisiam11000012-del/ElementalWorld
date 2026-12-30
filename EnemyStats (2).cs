using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public float maxHealth = 70, health = 70, damage = 12;
    public bool isBoss;
    public int xpReward = 35;
    bool dead;
    public void TakeDamage(float amount)
    {
        if (dead) return;
        health = Mathf.Max(0, health - Mathf.Abs(amount));
        if (health <= 0) Die();
    }
    void Die()
    {
        dead = true;
        PlayerStats p = FindObjectOfType<PlayerStats>();
        if (p) p.AddXP(xpReward);
        QuestSystem q = FindObjectOfType<QuestSystem>();
        if (q) q.RegisterKill();
        Destroy(gameObject, .15f);
    }
}
