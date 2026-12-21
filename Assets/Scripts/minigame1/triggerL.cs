using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class triggerL : MonoBehaviour
{
    public static int score = 0; // static because two objects share the same script
    public static int cubeCount = 0;
    string sideName;
    bool isCorrect;
    int maxCubes = 15;

    // texts
    public GameObject blackScreen;
    public GameObject whiteScreen;
    public TextMeshProUGUI textScore;
    public TextMeshProUGUI textPoint;
    public GameObject textLost;
    public GameObject textWon;

    //buttons
    public Button backLost;
    public Button backWon;

    void Start()
    {
        sideName = gameObject.name;
        score = 0;
        cubeCount = 0;

        // hide all the elements that show when the minigame ends
        textLost.gameObject.SetActive(false);
        textWon.gameObject.SetActive(false);
        blackScreen.gameObject.SetActive(false);
        whiteScreen.gameObject.SetActive(false);
        backLost.gameObject.SetActive(false);
        backWon.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider cube)
    {
        string cubeName = cube.gameObject.name;

        if (sideName == "toss")
        {
            if (cubeName.StartsWith("l"))
            {
                isCorrect = true;
                updateScore(isCorrect);
            }
            else
            {
                isCorrect = false;
                updateScore(isCorrect);
            }
        }
        else
        {
            if (cubeName.StartsWith("r"))
            {
                isCorrect = true;
                updateScore(isCorrect);
            }
            else
            {
                isCorrect = false;
                updateScore(isCorrect);
            }
        }
        Destroy(cube.gameObject);
        textScore.text = "Score: " + score;
    }

    void deleteText()
    {
        textPoint.text = "";
    }

    void updateScore(bool isCorrect)
    {
        if (cubeCount <= maxCubes) // When the game ends it's not necessary anymore
        {
            cubeCount++;
            if (isCorrect == true)
            {
                score++;
                textPoint.text = "+1";
                textPoint.color = Color.green;
            }
            else
            {
                score--;
                textPoint.text = "-1";
                textPoint.color = Color.red;
            }
            Invoke("deleteText", 1f);
        }
    }

    void Update()
    {
        if (sideName == "toss" && cubeCount > maxCubes)
        {
            if (score <= 10) // The player must have most correct to win
            {
                textLost.gameObject.SetActive(true);
                blackScreen.gameObject.SetActive(true);
                backLost.gameObject.SetActive(true);
                textScore.color = Color.red;
            }
            else if (score > 8)
            {
                textWon.gameObject.SetActive(true);
                whiteScreen.gameObject.SetActive(true);
                backWon.gameObject.SetActive(true);
                textScore.color = Color.green;
            }
        }
    }
}
