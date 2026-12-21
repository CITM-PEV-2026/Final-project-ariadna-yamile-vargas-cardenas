
using UnityEngine;
using System;

public class worldState : MonoBehaviour
{
    public static worldState Instance;

    private int world = 10;

    private string[] countdown =
    {
        "3... 2... 1...",
        "12 hours left",
        "5 days left",
        "2 weeks left",
        "3 months left",
        "7 months left",
        "1 year left",
        "3 years left",
        "6 years left",
        "12 years left",
        "15 years left",
        "21 years left",
        "67 years left",
        "102 years left",
        "314 years left",
        "539 years left",
        "1.000 years left",
        "8.329 years left",
        "50.762 years left",
        "1 billion years left",
        "∞ life"
    };

    public event Action<int> OnWorldStateChanged;

    public int World
    {
        get { return world; }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        OnWorldStateChanged?.Invoke(world);
    }

    public void IncreaseWorld()
    {
        if (world < 20)
        {
            world++;
            OnWorldStateChanged?.Invoke(world);
        }

        Debug.Log("World State: " + world);
    }

    public void DecreaseWorld()
    {
        if (world > 0)
        {
            world--;
            OnWorldStateChanged?.Invoke(world);
        }

        Debug.Log("World State: " + world);
    }

    public void ResetWorld()
    {
        world = 10;

        OnWorldStateChanged?.Invoke(world);

        Debug.Log("World State reset: " + world);
    }

    public string GetCountdown()
    {
        return countdown[world];
    }
}
