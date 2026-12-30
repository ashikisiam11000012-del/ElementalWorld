using UnityEngine;

[System.Serializable]
public class QuestData
{
    public string title = "A Threat in the Wild";
    public string description = "Defeat 5 enemies to protect the village.";
    public int goal = 5, progress;
    public bool completed;
}
public class QuestSystem : MonoBehaviour
{
    public QuestData active = new QuestData();
    public void RegisterKill()
    {
        if (active.completed) return;
        active.progress++;
        if (active.progress >= active.goal) active.completed = true;
    }
    public string GetText() => active.completed ? "QUEST COMPLETE! Reward: 100 XP" :
        active.title + "  " + active.progress + "/" + active.goal;
}
