using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public TouchField touchField;
    public float sensitivity = 0.1f;

    float yaw;
    float pitch;

    void Update()
    {
        Vector2 delta = touchField.Delta;

        yaw += delta.x * sensitivity;
        pitch -= delta.y * sensitivity;

        pitch = Mathf.Clamp(pitch, -80f, 80f);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}