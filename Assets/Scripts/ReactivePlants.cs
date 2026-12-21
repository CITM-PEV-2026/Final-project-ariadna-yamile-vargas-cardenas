
using UnityEngine;

public class ReactivePlants : MonoBehaviour
{
    public worldState stateOfTheWorld;

    public Renderer[] plants;

    public Color dystopianColor;
    public Color utopianColor;

    public float transitionSpeed = 2f;

    private Color targetColor;

    void Start()
    {
        stateOfTheWorld.OnWorldStateChanged += UpdatePlants;

        UpdatePlants(stateOfTheWorld.World);
    }

    void UpdatePlants(int world)
    {
        float value = world / 20f;

        targetColor = Color.Lerp(
            dystopianColor,
            utopianColor,
            value
        );
    }

    void Update()
    {
        foreach (Renderer plant in plants)
        {
            if (plant != null)
            {
                plant.material.color = Color.Lerp(
                    plant.material.color,
                    targetColor,
                    Time.deltaTime * transitionSpeed
                );
            }
        }
    }

    void OnDestroy()
    {
        if (stateOfTheWorld != null)
        {
            stateOfTheWorld.OnWorldStateChanged -= UpdatePlants;
        }
    }
}
