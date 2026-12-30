using UnityEngine;

// Optional helper for UI button OnClick events and joystick integrations.
public class MobileButtonBridge : MonoBehaviour
{
    public PlayerController player;
    public PlayerCombat combat;

    public void Attack() { if (combat) combat.Attack(); }
    public void CastMagic() { if (combat) combat.CastElemental(); }
    public void Jump() { if (player) player.Jump(); }
    public void MoveX(float x) { if (player) player.MobileMove(new Vector2(x, 0)); }
    public void MoveY(float y) { if (player) player.MobileMove(new Vector2(0, y)); }
    public void StopMove() { if (player) player.MobileMove(Vector2.zero); }
    public void SelectFire() { if (combat) combat.selectedElement = ElementType.Fire; }
    public void SelectWater() { if (combat) combat.selectedElement = ElementType.Water; }
    public void SelectIce() { if (combat) combat.selectedElement = ElementType.Ice; }
    public void SelectLightning() { if (combat) combat.selectedElement = ElementType.Lightning; }
}
