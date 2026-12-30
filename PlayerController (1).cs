using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5.5f;
    public float sprintSpeed = 8.5f;
    public float rotationSpeed = 12f;
    public float jumpHeight = 1.6f;
    public float gravity = -22f;
    public Transform cameraTransform;

    CharacterController controller;
    Vector3 velocity;
    Vector2 mobileInput;
    bool sprinting;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (Camera.main) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = mobileInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        input += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        sprinting = Input.GetKey(KeyCode.LeftShift);
        if (Input.GetKeyDown(KeyCode.Space)) Jump();
#endif
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }

        float speed = sprinting ? sprintSpeed : moveSpeed;
        controller.Move(move.normalized * speed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void MobileMove(Vector2 value) => mobileInput = Vector2.ClampMagnitude(value, 1f);
    public void SetSprint(bool value) => sprinting = value;

    public void Jump()
    {
        if (controller.isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
