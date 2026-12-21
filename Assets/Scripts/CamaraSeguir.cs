
using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraSeguir : MonoBehaviour
{
    public Transform personaje;

    public Vector3 desplazamiento = new Vector3(0, 8, -10);

    public float sensibilidad = 3f;

    private float rotacionX;
    private float rotacionY;

    void Start()
    {
        rotacionX = 0f;
        rotacionY = 0f;
    }

    void LateUpdate()
    {
        if (personaje == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.leftAltKey.isPressed &&
            Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Vector2 movimientoRaton = Mouse.current.delta.ReadValue();

        rotacionX += movimientoRaton.x * sensibilidad;
        rotacionY -= movimientoRaton.y * sensibilidad;

            rotacionY = Mathf.Clamp(rotacionY, -30f, 60f);
        }

        Quaternion rotacion = Quaternion.Euler(rotacionY, rotacionX, 0f);

        transform.position = personaje.position + rotacion * desplazamiento;
        transform.LookAt(personaje.position + Vector3.up * 1.5f);
    }
}
