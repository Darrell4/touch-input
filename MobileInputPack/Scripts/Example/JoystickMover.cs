using UnityEngine;

public class JoystickMover : MonoBehaviour
{
    public BaseJoystick joystick;
    public float speed = 5f;

    void Update()
    {
        Vector2 input = joystick.Direction;

        Vector3 movement = new Vector3(input.x, 0f, input.y);

        transform.position += movement * speed * Time.deltaTime;
    }
}