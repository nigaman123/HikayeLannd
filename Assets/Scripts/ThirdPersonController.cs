using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonController : MonoBehaviour
{
    public ProceduralCharacter character;
    public float walkSpeed = 3.4f;
    public float runSpeed = 6.2f;
    public float rotationSpeed = 13f;
    public float jumpHeight = 1.15f;
    private CharacterController motor;
    private float verticalVelocity;
    private float horizontalAmount;
    public bool IsMoving { get; private set; }
    public bool IsRunning { get; private set; }

    private void Awake() { motor = GetComponent<CharacterController>(); }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(x, 0f, z);
        input = Vector3.ClampMagnitude(input, 1f);

        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 direction = (forward * input.z + right * input.x).normalized;

        IsMoving = input.sqrMagnitude > 0.01f;
        IsRunning = IsMoving && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

        if (IsMoving)
        {
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, rotationSpeed * Time.deltaTime);
        }

        float speed = IsRunning ? runSpeed : walkSpeed;
        Vector3 velocity = direction * speed;

        if (motor.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (motor.isGrounded && Input.GetKeyDown(KeyCode.Space))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);

        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        velocity.y = verticalVelocity;
        motor.Move(velocity * Time.deltaTime);

        horizontalAmount = Mathf.MoveTowards(horizontalAmount, IsMoving ? 1f : 0f, Time.deltaTime * 6f);
        if (character != null) character.Animate(horizontalAmount, IsRunning, Time.deltaTime);
    }
}
