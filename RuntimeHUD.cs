using UnityEngine;
using UnityEngine.UI;
public class RuntimeHUD : MonoBehaviour
{
    public PlayerStats player;
    public PlayerCombat combat;
    public QuestSystem quest;
    Text info;
    void Start()
    {
        Canvas c = GetComponent<Canvas>();
        if (!c) c = gameObject.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        if (!GetComponent<CanvasScaler>()) gameObject.AddComponent<CanvasScaler>();
        if (!GetComponent<GraphicRaycaster>()) gameObject.AddComponent<GraphicRaycaster>();
        GameObject label = new GameObject("HUD Info");
        label.transform.SetParent(transform,false);
        RectTransform rt=label.AddComponent<RectTransform>();
        rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);
        rt.anchoredPosition=new Vector2(24,-20);rt.sizeDelta=new Vector2(760,140);
        info=label.AddComponent<Text>(); info.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        info.fontSize=22;info.color=Color.white;info.alignment=TextAnchor.UpperLeft;
    }
    void Update()
    {
        if (!info || !player) return;
        info.text=$"ELEMENTAL WORLD   LV {player.level}   HP {Mathf.CeilToInt(player.health)}/{player.maxHealth}\n" +
            $"STAMINA {Mathf.CeilToInt(player.stamina)}   XP {player.experience}   GOLD {player.coins}\n" +
            (quest ? quest.GetText() : "") + "\n" +
            (combat ? "Element: "+combat.selectedElement+"   Q: Cast   LMB: Attack" : "");
    }
}
