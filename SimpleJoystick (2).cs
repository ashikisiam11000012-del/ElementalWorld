using UnityEngine;
using UnityEngine.EventSystems;
public class SimpleJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public PlayerController player;
    public float radius=70;
    RectTransform rect;
    void Awake(){rect=transform as RectTransform;}
    public void OnPointerDown(PointerEventData e){OnDrag(e);}
    public void OnDrag(PointerEventData e)
    {
        if(!rect||!handle||!player)return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out Vector2 local);
        Vector2 v=Vector2.ClampMagnitude(local/radius,1);
        handle.anchoredPosition=v*radius;player.MobileMove(v);
    }
    public void OnPointerUp(PointerEventData e){if(handle)handle.anchoredPosition=Vector2.zero;if(player)player.MobileMove(Vector2.zero);}
}
