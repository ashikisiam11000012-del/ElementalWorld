using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public float maxHealth = 120, health = 120;
    public float maxStamina = 100, stamina = 100;
    public int level = 1, experience, coins;
    public UnityEvent onChanged;
    public void TakeDamage(float amount)
    {
        health = Mathf.Max(0, health - Mathf.Abs(amount));
        onChanged?.Invoke();
        if (health <= 0) Debug.Log("Hero defeated. Restore health or reload save.");
    }
    public void Heal(float amount) { health = Mathf.Min(maxHealth, health + Mathf.Abs(amount)); onChanged?.Invoke(); }
    public void UseStamina(float amount) { stamina = Mathf.Max(0, stamina - amount); }
    void Update() { stamina = Mathf.Min(maxStamina, stamina + 18 * Time.deltaTime); }
    public void AddXP(int amount)
    {
        experience += amount;
        int need = level * 100;
        while (experience >= need) { experience -= need; level++; maxHealth += 12; health = maxHealth; need = level * 100; }
        onChanged?.Invoke();
    }
}
