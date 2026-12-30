using UnityEngine;

public enum ElementType { Fire, Water, Ice, Lightning }

public class PlayerCombat : MonoBehaviour
{
    public Transform attackOrigin;
    public float attackRange = 2.2f;
    public float attackRadius = 1.1f;
    public float swordDamage = 25f;
    public float magicDamage = 35f;
    public float attackCooldown = 0.45f;
    public float magicCooldown = 3f;
    public ElementType selectedElement = ElementType.Fire;
    float nextAttack, nextMagic;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0)) Attack();
        if (Input.GetKeyDown(KeyCode.Q)) CastElemental();
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedElement = ElementType.Fire;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedElement = ElementType.Water;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selectedElement = ElementType.Ice;
        if (Input.GetKeyDown(KeyCode.Alpha4)) selectedElement = ElementType.Lightning;
#endif
    }

    public void Attack()
    {
        if (Time.time < nextAttack) return;
        nextAttack = Time.time + attackCooldown;
        Vector3 origin = attackOrigin ? attackOrigin.position : transform.position + Vector3.up;
        Vector3 center = origin + transform.forward * attackRange * 0.5f;
        foreach (Collider hit in Physics.OverlapSphere(center, attackRadius))
        {
            if (hit.transform.root == transform.root) continue;
            EnemyStats enemy = hit.GetComponentInParent<EnemyStats>();
            if (enemy) enemy.TakeDamage(swordDamage);
        }
    }

    public void CastElemental()
    {
        if (Time.time < nextMagic) return;
        nextMagic = Time.time + magicCooldown;
        Vector3 origin = transform.position + Vector3.up;
        Vector3 center = origin + transform.forward * 3f;
        foreach (Collider hit in Physics.OverlapSphere(center, 3f))
        {
            if (hit.transform.root == transform.root) continue;
            EnemyStats enemy = hit.GetComponentInParent<EnemyStats>();
            if (enemy) enemy.TakeDamage(magicDamage);
        }
        Debug.Log("Element cast: " + selectedElement);
    }
}
