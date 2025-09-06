using System.Collections;
using UnityEngine;
using TMPro;

public class TutorialSequence : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI tutorialText;
    public GameObject keyboardUI;
    public GameObject gamepadUI;

    [Header("Tutorial Steps")]
    [TextArea] public string[] tutorialSteps; 
    
    [Header("Gameplay")]
    public GameObject skier; 
    
    public float stepDelay = 2f; // seconds per step

    private void Start()
    {
        skier.SetActive(false);
        StartCoroutine(RunTutorial());
    }

    private IEnumerator RunTutorial()
    {
        // Detect input device at start
        bool useGamepad = InputHelper.IsGamepadActive();

        // Show correct controls UI
        foreach (Transform child in keyboardUI.transform)
        {
            child.gameObject.SetActive(!useGamepad);
        }
        gamepadUI.SetActive(useGamepad);

        // Step through tutorial messages
        foreach (var step in tutorialSteps)
        {
            tutorialText.text = step;
            yield return new WaitForSeconds(stepDelay);
        }

        // Hide after finishing
        tutorialText.text = "";
        keyboardUI.SetActive(false);
        gamepadUI.SetActive(false);
        
        skier.SetActive(true);
    }
}