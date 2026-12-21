
using UnityEngine;

public class ReactivePlants : MonoBehaviour
{
    private worldState stateOfTheWorld;

    public Renderer[] plants;

    public Color dystopianColor;
    public Color utopianColor;

    public float transitionSpeed = 4f;

    private Color targetColor;

    void Start()
    {
        stateOfTheWorld = worldState.Instance;

        if (stateOfTheWorld == null)
        {
            Debug.LogError("World Manager not found!");
            return;
        }

        stateOfTheWorld.OnWorldStateChanged += UpdatePlants;

        UpdatePlants(stateOfTheWorld.World);
    }

    void UpdatePlants(int world)
    {
        float value = world / 20f;

        // Makes each world state change more noticeable
        value = Mathf.SmoothStep(0f, 1f, value);

        targetColor = Color.Lerp(
            dystopianColor,
            utopianColor,
            value
        );

        Debug.Log("Plants reacting to world: " + world);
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
