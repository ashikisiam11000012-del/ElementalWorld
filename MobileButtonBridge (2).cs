using UnityEngine;
public class MobileButtonBridge : MonoBehaviour
{
    public PlayerController player;
    public PlayerCombat combat;
    public LockOnSystem lockOn;
    public void Attack(){if(combat)combat.Attack();}
    public void Magic(){if(combat)combat.CastElemental();}
    public void Jump(){if(player)player.Jump();}
    public void Fire(){if(combat)combat.SelectFire();}
    public void Water(){if(combat)combat.SelectWater();}
    public void Ice(){if(combat)combat.SelectIce();}
    public void Lightning(){if(combat)combat.SelectLightning();}
    public void Lock(){if(lockOn)lockOn.ToggleLock();}
}
