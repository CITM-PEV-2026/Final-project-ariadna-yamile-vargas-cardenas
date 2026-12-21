using UnityEngine;

public class BotonReset : MonoBehaviour
{
    public void ReiniciarMundo()
    {
        Debug.Log("¡Se ha pulsado el botón RESET!");

        if (worldState.Instance != null)
        {
            worldState.Instance.ResetWorld();
            Debug.Log("El mundo se ha reiniciado a 10");
        }
        else
        {
            Debug.LogError("No se encuentra el World Manager");
        }
    }
}