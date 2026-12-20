
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoLaberinto : MonoBehaviour
{
    public float velocidad = 5f;

    void Update()
    {
        Vector2 movimiento = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                movimiento.y = 1;

            if (Keyboard.current.sKey.isPressed)
                movimiento.y = -1;

            if (Keyboard.current.aKey.isPressed)
                movimiento.x = -1;

            if (Keyboard.current.dKey.isPressed)
                movimiento.x = 1;
        }

        Vector3 direccion = transform.forward * movimiento.y +
                            transform.right * movimiento.x;

        transform.position += direccion * velocidad * Time.deltaTime;
    }
}
