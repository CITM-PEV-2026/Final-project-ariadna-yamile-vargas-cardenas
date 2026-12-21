using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class ControladorHistoria : MonoBehaviour
{
    public VideoPlayer reproductorVideo;

    public VideoClip videoPersonaje1;
    public VideoClip videoPersonaje2;
    public VideoClip videoPersonaje3;
    public VideoClip videoPersonaje4;

    public Image fundido;
    public float duracionFundido = 1.5f;

    private bool videoTerminado = false;

    void Start()
    {
        int elegido = PlayerPrefs.GetInt("PersonajeElegido", 1);

        VideoClip videoElegido = null;

        switch (elegido)
        {
            case 1:
                videoElegido = videoPersonaje1;
                break;

            case 2:
                videoElegido = videoPersonaje2;
                break;

            case 3:
                videoElegido = videoPersonaje3;
                break;

            case 4:
                videoElegido = videoPersonaje4;
                break;
        }

        Color color = fundido.color;
        color.a = 0;
        fundido.color = color;

        if (videoElegido != null)
        {
            reproductorVideo.isLooping = false;
            reproductorVideo.playOnAwake = false;

            reproductorVideo.clip = videoElegido;

            reproductorVideo.loopPointReached += AlTerminarVideo;

            reproductorVideo.Play();
        }
        else
        {
            Debug.LogError("No se ha encontrado el vídeo del personaje.");
        }
    }

    void AlTerminarVideo(VideoPlayer video)
    {
        if (!videoTerminado)
        {
            videoTerminado = true;
            StartCoroutine(FinalizarHistoria());
        }
    }

    IEnumerator FinalizarHistoria()
    {
        float tiempo = 0;

        while (tiempo < duracionFundido)
        {
            tiempo += Time.deltaTime;

            Color color = fundido.color;
            color.a = Mathf.Clamp01(tiempo / duracionFundido);
            fundido.color = color;

            yield return null;
        }

        SceneManager.LoadScene("main");
    }
}