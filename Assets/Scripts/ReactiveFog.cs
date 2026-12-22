
using UnityEngine;

public class ReactiveFog : MonoBehaviour
{
    private worldState stateOfTheWorld;

    public float dystopianDensity = 0.05f;
    public float neutralDensity = 0.015f;
    public float utopianDensity = 0f;

    public float transitionSpeed = 2f;

    private float targetDensity;

    void Start()
    {
        stateOfTheWorld = worldState.Instance;

        if (stateOfTheWorld == null)
        {
            Debug.LogError("World Manager not found!");
            return;
        }

        stateOfTheWorld.OnWorldStateChanged += UpdateFog;

        UpdateFog(stateOfTheWorld.World);
    }

    void UpdateFog(int world)
    {
        if (world <= 10)
        {
            float value = world / 10f;

            targetDensity = Mathf.Lerp(
                dystopianDensity,
                neutralDensity,
                value
            );
        }
        else
        {
            float value = (world - 10) / 10f;

            targetDensity = Mathf.Lerp(
                neutralDensity,
                utopianDensity,
                value
            );
        }

        Debug.Log("Fog reacting to world: " + world);
    }

    void Update()
    {
        RenderSettings.fogDensity = Mathf.Lerp(
            RenderSettings.fogDensity,
            targetDensity,
            Time.deltaTime * transitionSpeed
        );
    }

    void OnDestroy()
    {
        if (stateOfTheWorld != null)
        {
            stateOfTheWorld.OnWorldStateChanged -= UpdateFog;
        }
    }
}
