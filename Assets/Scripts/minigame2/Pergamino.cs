using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Pergamino : MonoBehaviour
{
    int hasWon = 0; // 1 has won, 2 has lost

    public GameObject blackScreen;
    public GameObject whiteScreen;

    public GameObject textLost;
    public GameObject textWon;

    public GameObject papyrus;

    public GameObject confirmText;

    // Buttons
    public Button backLost;
    public Button backWon;

    public Button publish;
    public Button toss;

    public Button exit;
    public Button keepPlaying;

    public Button leaveFR;

    void Start()
    {
        textLost.gameObject.SetActive(false);
        textWon.gameObject.SetActive(false);
        blackScreen.gameObject.SetActive(false);
        whiteScreen.gameObject.SetActive(false);
        papyrus.gameObject.SetActive(false);
        backLost.gameObject.SetActive(false);
        backWon.gameObject.SetActive(false);
        publish.gameObject.SetActive(false);
        toss.gameObject.SetActive(false);
        confirmText.gameObject.SetActive(false);
        keepPlaying.gameObject.SetActive(false);
        leaveFR.gameObject.SetActive(false);
        exit.gameObject.SetActive(true);
    }

    void OnTriggerEnter(Collider player)
    {
        exit.gameObject.SetActive(false);
        whiteScreen.gameObject.SetActive(true);
        papyrus.gameObject.SetActive(true);
        publish.gameObject.SetActive(true);
        toss.gameObject.SetActive(true);
    }

    // Button actions

    public void ExitGame()
    {
        blackScreen.gameObject.SetActive(true);
        confirmText.gameObject.SetActive(true);
        keepPlaying.gameObject.SetActive(true);
        leaveFR.gameObject.SetActive(true);
        exit.gameObject.SetActive(false);
    }
    public void ReturnToGame()
    {
        blackScreen.gameObject.SetActive(false);
        confirmText.gameObject.SetActive(false);
        keepPlaying.gameObject.SetActive(false);
        leaveFR.gameObject.SetActive(false);
        exit.gameObject.SetActive(true);
    }
    
    public void GameOver()
    {
        hasWon = 2;
    }

    public void Published()
    {
        hasWon = 1;
    }

    void Update()
    {
        if (hasWon == 1)
        {
            papyrus.gameObject.SetActive(false);
            textWon.gameObject.SetActive(true);
            backWon.gameObject.SetActive(true);
            confirmText.gameObject.SetActive(false);
            keepPlaying.gameObject.SetActive(false);
            leaveFR.gameObject.SetActive(false);

        }
        else if (hasWon == 2)
        {
            papyrus.gameObject.SetActive(false);
            textLost.gameObject.SetActive(true);
            backLost.gameObject.SetActive(true);
            whiteScreen.gameObject.SetActive(false);
            blackScreen.gameObject.SetActive(true);
        }
    }
}
