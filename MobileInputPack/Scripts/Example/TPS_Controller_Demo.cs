using UnityEngine;

public class TPS_Mobile_Controller : MonoBehaviour
{
    public CharacterController controller;

    public BaseJoystick joystick;
    public TouchField touchField;

    public Transform cameraPivot;
    public Transform cameraTransform;

    public float speed = 6f;
    public float rotationSpeed = 12f;

    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    public float lookSensitivity = 0.2f;
    public float minLookAngle = -40f;
    public float maxLookAngle = 70f;

    float yVelocity;

    float cameraYaw;
    float cameraPitch;

    void Update()
    {
        Look();
        Move();
        FollowCamera();
    }

    void Look()
    {
        cameraYaw += touchField.Delta.x * lookSensitivity;
        cameraPitch -= touchField.Delta.y * lookSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, minLookAngle, maxLookAngle);

        cameraPivot.rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);
    }

    void Move()
    {
        float x = joystick.Direction.x;
        float z = joystick.Direction.y;

        Vector3 move = cameraPivot.forward * z + cameraPivot.right * x;
        move.y = 0f;

        // Normalize so speed stays constant
        move = move.normalized;

        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (controller.isGrounded && yVelocity < 0)
        {
            yVelocity = -2f;
        }

        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed;
        velocity.y = yVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

    public void Jump()
    {
        if (controller.isGrounded)
        {
            yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void FollowCamera()
    {
        cameraPivot.position = transform.position + Vector3.up * 1.3f;
    }
}