using UnityEngine;
public class SaveSystem : MonoBehaviour
{
    public PlayerStats player;
    public void Save()
    {
        if (!player) return;
        PlayerPrefs.SetFloat("EW_HP", player.health);
        PlayerPrefs.SetInt("EW_Level", player.level);
        PlayerPrefs.SetInt("EW_XP", player.experience);
        PlayerPrefs.SetInt("EW_Coins", player.coins);
        PlayerPrefs.SetFloat("EW_X", player.transform.position.x);
        PlayerPrefs.SetFloat("EW_Y", player.transform.position.y);
        PlayerPrefs.SetFloat("EW_Z", player.transform.position.z);
        PlayerPrefs.Save();
    }
    public void Load()
    {
        if (!player || !PlayerPrefs.HasKey("EW_HP")) return;
        player.health = PlayerPrefs.GetFloat("EW_HP", player.maxHealth);
        player.level = PlayerPrefs.GetInt("EW_Level", 1);
        player.experience = PlayerPrefs.GetInt("EW_XP", 0);
        player.coins = PlayerPrefs.GetInt("EW_Coins", 0);
        player.transform.position = new Vector3(PlayerPrefs.GetFloat("EW_X"), PlayerPrefs.GetFloat("EW_Y"), PlayerPrefs.GetFloat("EW_Z"));
    }
    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() { Save(); }
}
