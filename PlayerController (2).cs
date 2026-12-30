using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5.5f, sprintSpeed = 8.5f, rotationSpeed = 14f;
    public float jumpHeight = 1.7f, gravity = -24f;
    public Transform cameraTransform;
    public PlayerStats stats;
    CharacterController cc;
    Vector3 verticalVelocity;
    Vector2 mobileInput;
    bool mobileSprint;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (!stats) stats = GetComponent<PlayerStats>();
        if (Camera.main) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector2 input = mobileInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        input += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetKeyDown(KeyCode.Space)) Jump();
        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
        if (Input.GetMouseButtonDown(0)) Cursor.lockState = CursorLockMode.Locked;
        mobileSprint = Input.GetKey(KeyCode.LeftShift);
#endif
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 f = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 r = cameraTransform ? cameraTransform.right : Vector3.right;
        f.y = 0; r.y = 0; f.Normalize(); r.Normalize();
        Vector3 move = f * input.y + r * input.x;

        if (move.sqrMagnitude > .002f)
        {
            Quaternion look = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSpeed * Time.deltaTime);
        }

        float speed = (mobileSprint ? sprintSpeed : walkSpeed);
        if (stats && stats.stamina <= 0) speed = walkSpeed;
        if (mobileSprint && stats) stats.UseStamina(12f * Time.deltaTime);
        cc.Move(move * speed * Time.deltaTime);

        if (cc.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        verticalVelocity.y += gravity * Time.deltaTime;
        cc.Move(verticalVelocity * Time.deltaTime);
    }

    public void MobileMove(Vector2 v) => mobileInput = Vector2.ClampMagnitude(v, 1);
    public void SetSprint(bool value) => mobileSprint = value;
    public void Jump()
    {
        if (cc.isGrounded) verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
