using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControladorHistoria : MonoBehaviour
{
    public Image imagenHistoria;
    public GameObject botonSiguiente;

    public Sprite[] personaje1Cerradas = new Sprite[5];
    public Sprite[] personaje1Abiertas = new Sprite[4];

    public Sprite[] personaje2Cerradas = new Sprite[5];
    public Sprite[] personaje2Abiertas = new Sprite[4];

    public Sprite[] personaje3Cerradas = new Sprite[5];
    public Sprite[] personaje3Abiertas = new Sprite[4];

    public Sprite[] personaje4Cerradas = new Sprite[5];
    public Sprite[] personaje4Abiertas = new Sprite[4];

    private Sprite[] cerradas;
    private Sprite[] abiertas;

    private int diapositiva = 0;
    private Coroutine animacion;

    void Start()
    {
        int elegido = PlayerPrefs.GetInt("PersonajeElegido", 1);

        switch (elegido)
        {
            case 1:
                cerradas = personaje1Cerradas;
                abiertas = personaje1Abiertas;
                break;

            case 2:
                cerradas = personaje2Cerradas;
                abiertas = personaje2Abiertas;
                break;

            case 3:
                cerradas = personaje3Cerradas;
                abiertas = personaje3Abiertas;
                break;

            case 4:
                cerradas = personaje4Cerradas;
                abiertas = personaje4Abiertas;
                break;
        }

        for (int i = 0; i < 4; i++)
        {
            Debug.Log("Diapositiva " + i +
                " CERRADA: " + cerradas[i].name +
                " | ABIERTA: " + abiertas[i].name);
        }

        MostrarDiapositiva();
    }

    public void Avanzar()
    {
        if (animacion != null)
        {
            StopCoroutine(animacion);
            animacion = null;
        }

        if (diapositiva >= 4)
        {
            SceneManager.LoadScene("main");
            return;
        }

        diapositiva++;
        MostrarDiapositiva();
    }

    void MostrarDiapositiva()
    {
        if (diapositiva == 4)
        {
            imagenHistoria.sprite = cerradas[4];
            botonSiguiente.SetActive(true);
        }
        else
        {
            botonSiguiente.SetActive(true);
            animacion = StartCoroutine(AnimarBoca());
        }
    }

    IEnumerator AnimarBoca()
    {
        bool abierta = false;

        while (true)
        {
            if (abierta)
            {
                imagenHistoria.sprite = abiertas[diapositiva];
            }
            else
            {
                imagenHistoria.sprite = cerradas[diapositiva];
            }

            abierta = !abierta;

            yield return new WaitForSeconds(0.35f);
        }
    }
}


