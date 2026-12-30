using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public float detectRange = 18, attackRange = 2.1f, moveSpeed = 2.8f, attackInterval = 1.4f;
    CharacterController cc;
    float nextAttack;
    void Awake() { cc = GetComponent<CharacterController>(); }
    void Update()
    {
        if (!target)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) target = p.transform; else return;
        }
        Vector3 d = target.position - transform.position; d.y = 0;
        float dist = d.magnitude;
        if (dist > detectRange) return;
        if (dist > attackRange)
        {
            Vector3 dir = d.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 7 * Time.deltaTime);
            cc.SimpleMove(dir * moveSpeed);
        }
        else if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackInterval;
            PlayerStats ps = target.GetComponent<PlayerStats>();
            if (ps) ps.TakeDamage(GetComponent<EnemyStats>() ? GetComponent<EnemyStats>().damage : 10);
        }
    }
}
