using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public PlayerStats player;
    const string HealthKey = "EW_PlayerHealth";
    const string PosX = "EW_PosX", PosY = "EW_PosY", PosZ = "EW_PosZ";

    public void Save()
    {
        if (!player) return;
        PlayerPrefs.SetFloat(HealthKey, player.health);
        Transform t = player.transform;
        PlayerPrefs.SetFloat(PosX, t.position.x);
        PlayerPrefs.SetFloat(PosY, t.position.y);
        PlayerPrefs.SetFloat(PosZ, t.position.z);
        PlayerPrefs.Save();
        Debug.Log("Game saved.");
    }

    public void Load()
    {
        if (!player || !PlayerPrefs.HasKey(HealthKey)) return;
        player.health = PlayerPrefs.GetFloat(HealthKey, player.maxHealth);
        player.transform.position = new Vector3(
            PlayerPrefs.GetFloat(PosX), PlayerPrefs.GetFloat(PosY), PlayerPrefs.GetFloat(PosZ));
        Debug.Log("Game loaded.");
    }

    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() { Save(); }
}
