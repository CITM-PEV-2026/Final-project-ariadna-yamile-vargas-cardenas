using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Pergamino : MonoBehaviour
{
    bool hasWon;

    public GameObject blackScreen;
    public GameObject whiteScreen;
    public GameObject textLost;
    public GameObject textWon;
    public GameObject papyrus;

    // Buttons
    public Button backLost;
    public Button backWon;
    public Button publish;
    public Button toss;
    public Button exit;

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
    }

    void OnTriggerEnter(Collider player)
    {
        whiteScreen.gameObject.SetActive(true);
        papyrus.gameObject.SetActive(true);
        publish.gameObject.SetActive(true);
        toss.gameObject.SetActive(true);
    }
}
