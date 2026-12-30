using UnityEngine;

// Optional component: place on an enemy alongside EnemyStats to report defeat.
public class EnemyDefeatReporter : MonoBehaviour
{
    EnemyStats stats;
    bool reported;
    void Awake() { stats = GetComponent<EnemyStats>(); }
    void Update()
    {
        if (!reported && stats && stats.health <= 0)
        {
            reported = true;
            if (GameManager.Instance) GameManager.Instance.RegisterEnemyDefeat();
        }
    }
}
