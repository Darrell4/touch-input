using UnityEngine;

public class FPS_Controller_Demo : MonoBehaviour
{
    public CharacterController controller;

    public BaseJoystick joystick;
    public TouchField touchField;

    public Transform cameraTransform;

    public float speed = 6f;
    public float lookSensitivity = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 2f;

    float xRotation = 0f;
    float yVelocity;

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        float lookX = touchField.Delta.x * lookSensitivity * Time.deltaTime;
        float lookY = touchField.Delta.y * lookSensitivity * Time.deltaTime;

        xRotation -= lookY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * lookX);
    }

    void Move()
    {
        float x = joystick.Direction.x;
        float z = joystick.Direction.y;

        Vector3 move = transform.right * x + transform.forward * z;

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
}