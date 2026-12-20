using UnityEngine;

public class EsferasMareo : MonoBehaviour
{
    private Renderer esfera;

    void Start()
    {
        esfera = GetComponent<Renderer>();
    }

    public void PonerGris()
    {
        if (esfera != null)
        {
            esfera.material.color = Color.grey;
        }
    }
}