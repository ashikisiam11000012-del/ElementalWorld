using UnityEngine;
public class LockOnSystem : MonoBehaviour
{
    public Transform target;
    public float range = 24;
    public void ToggleLock()
    {
        if (target) { target = null; return; }
        EnemyStats[] enemies = FindObjectsOfType<EnemyStats>();
        float best = range;
        foreach (var e in enemies)
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < best) { best = d; target = e.transform; }
        }
    }
    void LateUpdate()
    {
        if (!target) return;
        Vector3 d = target.position - transform.position; d.y = 0;
        if (d.sqrMagnitude > range * range) target = null;
        else if (d.sqrMagnitude > .1f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 3*Time.deltaTime);
    }
}
