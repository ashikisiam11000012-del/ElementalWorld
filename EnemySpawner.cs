using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int count = 8;
    public float radius = 35f;

    void Start()
    {
        if (!enemyPrefab) return;
        for (int i = 0; i < count; i++)
        {
            Vector2 p = Random.insideUnitCircle * radius;
            Instantiate(enemyPrefab, new Vector3(p.x, 1, p.y), Quaternion.identity);
        }
    }
}
