using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public PlayerStats player;
    public PlayerCombat combat;
    public Text healthText;
    public Text statusText;

    void Update()
    {
        if (player && healthText)
            healthText.text = $"HP: {Mathf.CeilToInt(player.health)} / {Mathf.CeilToInt(player.maxHealth)}";
        if (combat && statusText)
            statusText.text = $"Element: {combat.selectedElement}   |   Q: Magic   |   LMB: Attack";
    }
}
