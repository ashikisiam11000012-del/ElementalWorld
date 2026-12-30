using UnityEngine;

public class BasicFollowTarget : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2, 0);
    public float speed = 4f;
    void LateUpdate()
    {
        if (!target) return;
        transform.position = Vector3.Lerp(transform.position, target.position + offset, speed * Time.deltaTime);
    }
}
