using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject[] cubeList;
    int cubePos;

    void spawnCube()
    {
       cubePos = Random.Range(0, cubeList.Length); // detrmines which cube spawns
        Instantiate(cubeList[cubePos], transform.position, Quaternion.identity);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string spawnerName = gameObject.name;

        // because both spawners share the same script, make one wait 3 seconds to start spawning so they don't start at the same time
        if (spawnerName == "leftSpawner")
        {
            InvokeRepeating("spawnCube", 0f, 5f);
        }
        else
        {
            InvokeRepeating("spawnCube", 3f, 5f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
