using UnityEngine;

public class FinalJuego : MonoBehaviour
{
    public GameObject canvasFinal;

    private void Start()
    {
        canvasFinal.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        canvasFinal.SetActive(true);
        Time.timeScale = 0f;
    }
}