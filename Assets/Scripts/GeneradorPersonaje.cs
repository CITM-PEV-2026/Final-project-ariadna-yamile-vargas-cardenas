
using UnityEngine;

public class GeneradorPersonaje : MonoBehaviour
{
    public GameObject personaje1;
    public GameObject personaje2;
    public GameObject personaje3;
    public GameObject personaje4;

    public Transform puntoAparicion;
    public CamaraSeguir camara;

    void Start()
    {
        int elegido = PlayerPrefs.GetInt("PersonajeElegido", 1);

        GameObject personajeSeleccionado = null;

        switch (elegido)
        {
            case 1:
                personajeSeleccionado = personaje1;
                break;

            case 2:
                personajeSeleccionado = personaje2;
                break;

            case 3:
                personajeSeleccionado = personaje3;
                break;

            case 4:
                personajeSeleccionado = personaje4;
                break;
        }

        if (personajeSeleccionado != null)
        {
            GameObject personajeCreado = Instantiate(
                personajeSeleccionado,
                puntoAparicion.position,
                puntoAparicion.rotation
            );

            // Asignar personaje a la cámara
            camara.personaje = personajeCreado.transform;

            // Asignar cámara al movimiento del personaje
            MovimientoPersonaje movimiento = personajeCreado.GetComponent<MovimientoPersonaje>();

            if (movimiento != null)
            {
                movimiento.camara = Camera.main.transform;
            }
        }
    }
}
