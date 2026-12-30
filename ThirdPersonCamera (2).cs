using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3.1f, -5.8f);
    public float sensitivity = 2.8f, smooth = 14f;
    public float minPitch = -25, maxPitch = 68;
    float yaw, pitch = 15;
    Vector2 touchStart;
    bool touching;

    void Start()
    {
        if (target) yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (!target) return;
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity * 5;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity * 5;
        }
#endif
        // Right-side screen drag for mobile camera orbit.
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.position.x > Screen.width * .38f)
            {
                if (t.phase == TouchPhase.Began) { touchStart = t.position; touching = true; }
                else if (touching && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
                {
                    Vector2 delta = t.position - touchStart;
                    yaw += delta.x * .12f * Time.deltaTime * 60f;
                    pitch -= delta.y * .12f * Time.deltaTime * 60f;
                    touchStart = t.position;
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) touching = false;
            }
        }
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 focus = target.position + Vector3.up * 1.45f;
        Vector3 desired = focus + rot * offset;
        if (Physics.Linecast(focus, desired, out RaycastHit hit)) desired = hit.point + hit.normal * .25f;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(focus - transform.position);
    }
}
