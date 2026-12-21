
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPersonaje : MonoBehaviour
{
    public float velocidad = 5f;
    public float gravedad = -9.81f;
    public float velocidadGiro = 8f;

    public Transform camara;

    private CharacterController controlador;
    private Vector3 velocidadVertical;

    private Quaternion orientacionInicial;

    void Start()
    {
        controlador = GetComponent<CharacterController>();

        // Guardar la orientación original del personaje
        orientacionInicial = transform.rotation;
    }

    void Update()
    {
        float horizontal = 0;
        float vertical = 0;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontal = -1;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontal = 1;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                vertical = 1;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                vertical = -1;
        }

        // Dirección según la cámara
        Vector3 direccionCamara = camara.forward;
        direccionCamara.y = 0;
        direccionCamara.Normalize();

        Vector3 derechaCamara = camara.right;
        derechaCamara.y = 0;
        derechaCamara.Normalize();

        // Movimiento
        Vector3 movimiento = direccionCamara * vertical + derechaCamara * horizontal;
        movimiento.Normalize();

        // Mantener la orientación original del personaje
        if (direccionCamara != Vector3.zero)
        {
            Quaternion rotacionCamara = Quaternion.LookRotation(direccionCamara);

            Quaternion rotacionInicialCamara = Quaternion.LookRotation(
                new Vector3(0, 0, 1)
            );

            Quaternion diferencia = Quaternion.Inverse(rotacionInicialCamara) * orientacionInicial;

            Quaternion rotacionObjetivo = rotacionCamara * diferencia;

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacionObjetivo,
                velocidadGiro * Time.deltaTime
            );
        }

        // Aplicar movimiento
        controlador.Move(movimiento * velocidad * Time.deltaTime);

        // Gravedad
        if (controlador.isGrounded && velocidadVertical.y < 0)
            velocidadVertical.y = -2f;

        velocidadVertical.y += gravedad * Time.deltaTime;
        controlador.Move(velocidadVertical * Time.deltaTime);
    }
}
