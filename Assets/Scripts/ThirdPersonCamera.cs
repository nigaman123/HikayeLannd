using UnityEngine;

public sealed class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public ThirdPersonController controller;
    public float distance = 4.4f;
    public float height = 1.55f;
    public float mouseSensitivity = 2.2f;
    public float followSmoothness = 14f;
    public float minPitch = -25f;
    public float maxPitch = 68f;
    private float yaw;
    private float pitch = 13f;

    private void Start()
    {
        Vector3 angles = target != null ? target.eulerAngles : Vector3.zero;
        yaw = angles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool unlock = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = unlock;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        Vector3 desired = focus - orbit * Vector3.forward * distance;
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followSmoothness);
        transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
    }
}
