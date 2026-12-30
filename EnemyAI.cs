using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public float detectRange = 12f;
    public float attackRange = 1.8f;
    public float moveSpeed = 2.6f;
    public float attackInterval = 1.5f;
    CharacterController controller;
    float nextAttack;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
            else return;
        }

        Vector3 delta = target.position - transform.position;
        delta.y = 0;
        float distance = delta.magnitude;
        if (distance > detectRange) return;

        if (distance > attackRange)
        {
            Vector3 direction = delta.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 8f * Time.deltaTime);
            controller.SimpleMove(direction * moveSpeed);
        }
        else if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackInterval;
            PlayerStats stats = target.GetComponent<PlayerStats>();
            if (stats) stats.TakeDamage(10f);
        }
    }
}
