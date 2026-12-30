using UnityEngine;
using UnityEngine.EventSystems;

// Attach to a UI joystick background. Assign its handle and the PlayerController.
public class SimpleJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public PlayerController player;
    public float radius = 65f;
    RectTransform rect;

    void Awake() { rect = transform as RectTransform; }

    public void OnPointerDown(PointerEventData eventData) { OnDrag(eventData); }

    public void OnDrag(PointerEventData eventData)
    {
        if (!rect || !handle || !player) return;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position,
            eventData.pressEventCamera, out local);
        Vector2 value = Vector2.ClampMagnitude(local / radius, 1f);
        handle.anchoredPosition = value * radius;
        player.MobileMove(value);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (handle) handle.anchoredPosition = Vector2.zero;
        if (player) player.MobileMove(Vector2.zero);
    }
}
