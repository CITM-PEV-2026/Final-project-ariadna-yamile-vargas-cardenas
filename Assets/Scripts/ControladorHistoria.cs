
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

        if (reproductorVideo == null || fundido == null)
        {
            Debug.LogError("Falta conectar el reproductor o el fundido.");
            return;
        }

        if (videoElegido == null)
        {
            Debug.LogError("No hay vídeo asignado al personaje elegido.");
            return;
        }

        Color color = fundido.color;
        color.a = 0;
        fundido.color = color;

        reproductorVideo.Stop();
        reproductorVideo.playOnAwake = false;
        reproductorVideo.isLooping = false;
        reproductorVideo.source = VideoSource.VideoClip;
        reproductorVideo.clip = videoElegido;

        reproductorVideo.loopPointReached += AlTerminarVideo;

        StartCoroutine(PrepararVideo());
    }

    IEnumerator PrepararVideo()
    {
        reproductorVideo.Prepare();

        while (!reproductorVideo.isPrepared)
        {
            yield return null;
        }

        reproductorVideo.Play();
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

    void OnDestroy()
    {
        if (reproductorVideo != null)
        {
            reproductorVideo.loopPointReached -= AlTerminarVideo;
        }
    }
}