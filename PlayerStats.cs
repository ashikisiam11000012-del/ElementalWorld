using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health = 100f;
    public UnityEvent onChanged;

    public void TakeDamage(float amount)
    {
        health = Mathf.Max(0, health - Mathf.Abs(amount));
        onChanged?.Invoke();
        if (health <= 0) Debug.Log("Player defeated!");
    }

    public void Heal(float amount)
    {
        health = Mathf.Min(maxHealth, health + Mathf.Abs(amount));
        onChanged?.Invoke();
    }
}
