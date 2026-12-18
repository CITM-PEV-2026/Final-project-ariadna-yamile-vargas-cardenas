using UnityEngine;
using UnityEngine.SceneManagement;

public class SeleccionarPersonaje : MonoBehaviour
{
    public void ElegirPersonaje(int personaje)
    {
        PlayerPrefs.SetInt("PersonajeElegido", personaje);
        SceneManager.LoadScene("Historia");
    }
}

