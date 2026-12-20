
using UnityEngine;
using System.Collections;

public class MareoPlatform : MonoBehaviour
{
    private bool utilizada = false;

    public float velocidadReducida = 2f;
    public float duracionLentitud = 1.5f;
    public float duracionGiro = 0.25f;

    public EsferasMareo[] esferas;

    void OnTriggerEnter(Collider other)
    {
        if (utilizada || !other.CompareTag("Player"))
            return;

        utilizada = true;

        // Cambiar las esferas a gris
        foreach (EsferasMareo esfera in esferas)
        {
            if (esfera != null)
                esfera.PonerGris();
        }

        MovimientoLaberinto movimiento =
            other.GetComponent<MovimientoLaberinto>();

        if (movimiento != null)
            StartCoroutine(GirarPersonaje(other.transform, movimiento));
    }

    IEnumerator GirarPersonaje(
        Transform personaje,
        MovimientoLaberinto movimiento)
    {
        movimiento.enabled = false;

        float tiempo = 0f;

        Quaternion rotacionInicial = personaje.rotation;
        Quaternion rotacionFinal =
            rotacionInicial * Quaternion.Euler(0, 90, 0);

        while (tiempo < duracionGiro)
        {
            tiempo += Time.deltaTime;

            personaje.rotation = Quaternion.Slerp(
                rotacionInicial,
                rotacionFinal,
                tiempo / duracionGiro
            );

            yield return null;
        }

        personaje.rotation = rotacionFinal;
        movimiento.enabled = true;

        float velocidadOriginal = movimiento.velocidad;

        movimiento.velocidad = velocidadReducida;

        yield return new WaitForSeconds(duracionLentitud);

        movimiento.velocidad = velocidadOriginal;
    }
}
