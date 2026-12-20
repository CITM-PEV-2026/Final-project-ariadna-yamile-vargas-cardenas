using Unity.VisualScripting;
using UnityEditor.SpeedTree.Importer;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class minigame3 : MonoBehaviour
{
    public worldState worldStateManager;

    public InputActionAsset InputActions;
    public Material[] colours;
    public GameObject[] balls = new GameObject[9];

    public TMPro.TextMeshProUGUI level;
    public TMPro.TextMeshProUGUI TotalPoints;
    public TMPro.TextMeshProUGUI timeLeft;

    public Button backLost;
    public Button backWon;

    public GameObject gameWon;
    public GameObject gameOver;
    public GameObject blackScreen;
    public GameObject whiteScreen;

    private int OddOneOut;
    private int colour = 0;
    private int OddColour = 1;
    private int Points = 0;
    private int currentRound;

    private float timer;

    bool playing;

    private InputAction clicking;

    private void Awake()
    {
        gameWon.gameObject.SetActive(false);
        gameOver.gameObject.SetActive(false);
        backLost.gameObject.SetActive(false);
        backWon.gameObject.SetActive(false);
        blackScreen.gameObject.SetActive(false);
        whiteScreen.gameObject.SetActive(false);

        clicking = InputSystem.actions.FindAction("Clicking");
        clicking.Enable();
        clicking.performed += ctx => CheckClick();
        timer = 35f;
        currentRound = 1;
        Round();
    }

    //idea: fer com comprovar que s'ha clicat la q és de color diferent
    //mirant si el color coincideix amb el del array
    //sempre els pars (i el 0) son els colors bons (0, 2, 4, 6)
    //i els impars son els dolents (1, 3, 5, 7)

    private void Round()
    {
        for (int i = 0; i < balls.Length; i++)
        {
            balls[i].GetComponent<Renderer>().material.color = colours[colour].color;

        }

        //we choose a random ball to have the bad colour
        OddOneOut = Random.Range(0, 8);

        balls[OddOneOut].GetComponent<Renderer>().material.color = colours[OddColour].color;
        OddColour = OddColour + 2;

        colour = colour + 2; ; //we skip two numbers so we don't choose an
                               //odd colour as the main one

        playing = true;

    }

    private void Update()
    {
        if (playing)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                EndOfGame(false);
                playing = false;
            }
        }

        level.text = "Level: " + currentRound;
        timeLeft.text = "Time: " + timer.ToString("F0");
        TotalPoints.text = "Points: " + Points;
    }


    private void CheckClick()
    {

        if (clicking.WasPressedThisFrame())
        {

            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject clickedBall = hit.collider.gameObject;

                if (clickedBall == balls[OddOneOut])
                {
                    Points++;
                    playing = false;

                    if (currentRound < 15)
                    {
                        currentRound++;
                        Invoke(nameof(Round), 0f);
                    }

                    else
                    {
                        EndOfGame(true);
                    }
                }
                else
                {
                    playing = false;
                    Points--;
                    EndOfGame(false);
                }
            }

        }
    }

    private void EndOfGame(bool WonLost)
    {
        if (WonLost == true)
        {
            if (worldStateManager != null)
                WorldStats();
            level.gameObject.SetActive(false);
            timeLeft.gameObject.SetActive(false);
            TotalPoints.gameObject.SetActive(false);
            Destroy(TotalPoints);

            if (gameWon != null)
                gameWon.gameObject.SetActive(true);
                whiteScreen.gameObject.SetActive(true);
            if (backWon != null)
                backWon.gameObject.SetActive(true);

        }

        else
        {
            if (worldStateManager != null)
                WorldStats();
            level.gameObject.SetActive(false);
            timeLeft.gameObject.SetActive(false);
            TotalPoints.gameObject.SetActive(false);

            if (gameOver != null)
                gameOver.gameObject.SetActive(true);
                blackScreen.gameObject.SetActive(true);
            if (backLost != null)
                backLost.gameObject.SetActive(true);

        }

    }
    public void LoadScene()
    {
        SceneManager.LoadScene("main");
    }

    public void WorldStats()
    {

        if (Points <= 0)
        {
            worldStateManager.DecreaseWorld();
            worldStateManager.DecreaseWorld();
        }

        else if (Points > 0 && Points <= 6)
        {
            //we are running a strict program LMAO, otherwise
            //it would be too easy to win
            worldStateManager.DecreaseWorld();
        }

        else if (Points > 6 && Points <= 12)
        {
            worldStateManager.IncreaseWorld();
        }

        else
        {
            worldStateManager.IncreaseWorld();
            worldStateManager.IncreaseWorld();
        }

    }

}