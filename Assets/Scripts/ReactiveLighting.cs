
using UnityEngine;

public class ReactiveLighting : MonoBehaviour
{
    private worldState stateOfTheWorld;

    public Light directionalLight;

    public float dystopianIntensity = 0.3f;
    public float utopianIntensity = 1.5f;

    public float transitionSpeed = 2f;

    private float targetIntensity;

    void Start()
    {
        stateOfTheWorld = worldState.Instance;

        if (stateOfTheWorld == null)
        {
            Debug.LogError("World Manager not found!");
            return;
        }

        stateOfTheWorld.OnWorldStateChanged += UpdateLighting;

        UpdateLighting(stateOfTheWorld.World);
    }

    void UpdateLighting(int world)
    {
        float value = world / 20f;

        targetIntensity = Mathf.Lerp(
            dystopianIntensity,
            utopianIntensity,
            value
        );

        Debug.Log("Lighting reacting to world: " + world);
    }

    void Update()
    {
        if (directionalLight != null)
        {
            directionalLight.intensity = Mathf.Lerp(
                directionalLight.intensity,
                targetIntensity,
                Time.deltaTime * transitionSpeed
            );
        }
    }

    void OnDestroy()
    {
        if (stateOfTheWorld != null)
        {
            stateOfTheWorld.OnWorldStateChanged -= UpdateLighting;
        }
    }
}
