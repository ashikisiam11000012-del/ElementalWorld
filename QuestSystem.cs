using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Quest
{
    public string title = "Clear the forest";
    public string description = "Defeat 3 forest monsters.";
    public int requiredKills = 3;
    public int currentKills;
    public bool completed;
}

public class QuestSystem : MonoBehaviour
{
    public Quest activeQuest = new Quest();
    public UnityEvent onQuestUpdated;

    public void RegisterKill()
    {
        if (activeQuest.completed) return;
        activeQuest.currentKills++;
        if (activeQuest.currentKills >= activeQuest.requiredKills)
        {
            activeQuest.completed = true;
            Debug.Log("Quest completed: " + activeQuest.title);
        }
        onQuestUpdated?.Invoke();
    }

    public string GetQuestText()
    {
        return activeQuest.completed ? "Quest complete!" :
            $"{activeQuest.title} ({activeQuest.currentKills}/{activeQuest.requiredKills})";
    }
}
