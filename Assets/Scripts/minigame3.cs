using UnityEditor.SpeedTree.Importer;
using UnityEngine;
using UnityEngine.InputSystem;

public class minigame3 : MonoBehaviour
{
    public InputActionAsset InputActions;
    public Material[] colours;
    public GameObject[] balls = new GameObject[9];

    private InputAction clicking;

    private void Awake()
    {
        clicking = InputSystem.actions.FindAction("RightClick");
    }

    private void FixedUpdate()
    {
        for (int i = 0; i < colours.Length; i++) {

            //idea: fer com comprovar que s'ha clicat la q és de color diferent
            //mirant si el color coincideix amb el del array
            //sempre els pars (i el 0) son els colors bons (0, 2, 4, 6)
            //i els impars son els dolents (1, 3, 5, 7)

            i++;

            GameObject OddOneOut;

            for (int a = 0; a < balls.Length; a++){

                if(balls[a].GetComponent<Renderer>().material.color = colours[i])
                    OddOneOut = balls[a];

            }


        }
    }

}
