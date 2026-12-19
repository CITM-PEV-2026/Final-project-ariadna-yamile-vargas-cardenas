using UnityEngine;

public class CamaraSeguir : MonoBehaviour
{
    public Transform personaje;

    public Vector3 desplazamiento = new Vector3(0, 8, -10);

    void LateUpdate()
    {
        if (personaje != null)
        {
            transform.position = personaje.position + desplazamiento;
            transform.LookAt(personaje);
        }
    }
}





