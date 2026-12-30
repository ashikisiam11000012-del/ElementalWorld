using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public int defeatedEnemies;
    public int experience;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void RegisterEnemyDefeat()
    {
        defeatedEnemies++;
        experience += 25;
    }
}
