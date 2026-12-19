using UnityEngine;
using UnityEngine.InputSystem;

public class tiltTable : MonoBehaviour
{
    public float speed = 0.8f;
    public float max_angle = 25f;
    private float current_angle = 0f;

    void OnTilt(InputValue value)
    {

        float mousePos = value.Get<Vector2>().x;

        current_angle = current_angle - (mousePos * speed);

        // limit so the table doesn't tilt more than necessary
        if (current_angle > max_angle)
        {
            current_angle = max_angle;
        }
        else if (current_angle < -max_angle)
        {
            current_angle = -max_angle;
        }

        transform.rotation = Quaternion.Euler(0, 0, current_angle);
    }
}
