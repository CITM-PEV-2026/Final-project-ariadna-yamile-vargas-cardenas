
using UnityEngine;

public class ReactiveFog : MonoBehaviour
{
    private worldState stateOfTheWorld;

    public float dystopianDensity = 0.05f;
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
        float value = world / 20f;

        targetDensity = Mathf.Lerp(
            dystopianDensity,
            utopianDensity,
            value
        );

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
