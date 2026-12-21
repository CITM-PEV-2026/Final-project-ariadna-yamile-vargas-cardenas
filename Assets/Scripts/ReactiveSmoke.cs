
using UnityEngine;

public class ReactiveSmoke : MonoBehaviour
{
    private worldState stateOfTheWorld;

    public ParticleSystem[] smokeEffects;

    public float dystopianEmission = 40f;
    public float utopianEmission = 0f;

    public float transitionSpeed = 2f;

    private float targetEmission;

    void Start()
    {
        stateOfTheWorld = worldState.Instance;

        if (stateOfTheWorld == null)
        {
            Debug.LogError("World Manager not found!");
            return;
        }

        stateOfTheWorld.OnWorldStateChanged += UpdateSmoke;

        UpdateSmoke(stateOfTheWorld.World);
    }

    void UpdateSmoke(int world)
    {
        float value = world / 20f;

        targetEmission = Mathf.Lerp(
            dystopianEmission,
            utopianEmission,
            value
        );

        Debug.Log("Smoke reacting to world: " + world);
    }

    void Update()
    {
        foreach (ParticleSystem smoke in smokeEffects)
        {
            if (smoke != null)
            {
                var emission = smoke.emission;

                emission.rateOverTime = Mathf.Lerp(
                    emission.rateOverTime.constant,
                    targetEmission,
                    Time.deltaTime * transitionSpeed
                );
            }
        }
    }

    void OnDestroy()
    {
        if (stateOfTheWorld != null)
        {
            stateOfTheWorld.OnWorldStateChanged -= UpdateSmoke;
        }
    }
}
