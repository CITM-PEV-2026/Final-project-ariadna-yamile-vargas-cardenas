
using UnityEngine;

public class GeneradorPersonajeLaberinto : MonoBehaviour
{
    public GameObject personaje1;
    public GameObject personaje2;
    public GameObject personaje3;
    public GameObject personaje4;

    public Transform puntoAparicion;

    void Start()
    {
        int elegido = PlayerPrefs.GetInt("PersonajeElegido", 3);
        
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
            GameObject jugador = Instantiate(
                personajeSeleccionado,
                puntoAparicion.position,
                puntoAparicion.rotation
            );

            jugador.AddComponent<MovimientoLaberinto>();
        }
        else
        {
            Debug.LogError("No se ha encontrado el personaje seleccionado.");
        }
    }
}

