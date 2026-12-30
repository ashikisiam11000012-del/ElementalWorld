using UnityEngine;

public class ElementalProjectile : MonoBehaviour
{
    public float speed = 18, damage = 38, life = 3;
    public ElementType element;
    public GameObject impactPrefab;
    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        life -= Time.deltaTime;
        if (life <= 0) Destroy(gameObject);
    }
    void OnTriggerEnter(Collider other)
    {
        EnemyStats enemy = other.GetComponentInParent<EnemyStats>();
        if (enemy) { enemy.TakeDamage(damage); Destroy(gameObject); }
    }
}
