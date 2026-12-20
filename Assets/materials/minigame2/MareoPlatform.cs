using UnityEngine;

public class MareoPlatform : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.Rotate(0, 90, 0);

            Debug.Log("¡El personaje ha girado 90 grados!");
        }
    }
}