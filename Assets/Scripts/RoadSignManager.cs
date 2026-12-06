
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoadSignManager : MonoBehaviour
{
    public static RoadSignManager Instance;

    [Header("UI")]
    public GameObject signSelectionPanel;
    public Button leftOptionButton;
    public Button rightOptionButton;

    [Header("Interaction Prompt")]
    public GameObject interactionPromptPanel;
    public TMP_Text interactionPromptText;

    [Header("Level Completion")]
    public GameObject level1CompletionPanel;
    public GameObject completionBackground;
    public AudioSource completionMusic;
    public Button continueButton;

    [Header("Feedback Panels")]
    public GameObject correctAnswerPanel;
    public GameObject wrongAnswerPanel;
    public TMP_Text correctAnswerText;
    public TMP_Text wrongAnswerText;
    public TMP_Text observationScoreText;
    public Level1HUDController hudController;

    [Header("Answer Sounds")]
    public AudioSource correctAnswerSound;
    public AudioSource wrongAnswerSound;

    [Header("Other Sounds")]
    public AudioSource triggerNotificationSound;
    public AudioSource panelOpeningSound;

    private RoadSignInteraction currentSign;

    private int observationScore = 0;
    private int cluesFound = 0;
    private const int totalClues = 3;

    private bool answerProcessing = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        signSelectionPanel.SetActive(false);
        interactionPromptPanel.SetActive(false);
        correctAnswerPanel.SetActive(false);
        wrongAnswerPanel.SetActive(false);

        leftOptionButton.onClick.AddListener(() =>
            SelectDirection(RoadSignInteraction.SignDirection.Left));

        rightOptionButton.onClick.AddListener(() =>
            SelectDirection(RoadSignInteraction.SignDirection.Right));

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }
    }

    private void Update()
    {
        if (currentSign != null &&
            Input.GetKeyDown(KeyCode.E) &&
            !signSelectionPanel.activeSelf &&
            !answerProcessing)
        {
            signSelectionPanel.SetActive(true);

            if (panelOpeningSound != null)
                panelOpeningSound.Play();
        }
    }

    public void SetCurrentSign(RoadSignInteraction sign)
    {
        currentSign = sign;

        interactionPromptPanel.SetActive(true);
        interactionPromptText.text = "Press E to inspect road sign";

        if (triggerNotificationSound != null)
            triggerNotificationSound.Play();
    }

    public void ClearCurrentSign(RoadSignInteraction sign)
    {
        if (currentSign == sign)
        {
            currentSign = null;
            interactionPromptPanel.SetActive(false);
            signSelectionPanel.SetActive(false);
        }
    }

    private void SelectDirection(
        RoadSignInteraction.SignDirection selected)
    {
        if (currentSign == null || answerProcessing)
            return;

        if (selected == currentSign.correctDirection)
        {
            // Mark this sign as solved
            currentSign.isSolved = true;
            currentSign = null;

            // Hide interaction prompt
            interactionPromptPanel.SetActive(false);

            // Increase clue count
            cluesFound++;

            if (hudController != null)
            {
                hudController.AddClue();
            }

            // Increase observation score
            observationScore += 10;

            if (observationScoreText != null)
            {
                observationScoreText.text =
                    "OBSERVATION: " + observationScore;
            }

            // Correct answer message
            correctAnswerText.text =
                "CORRECT! +10 OBSERVATION\nClues discovered: "
                + cluesFound + " / " + totalClues;

            StartCoroutine(ShowFeedback(true));

            Debug.Log("Correct direction! Clue discovered.");
        }
        else
        {
            // Wrong answer message
            wrongAnswerText.text =
                "WRONG DIRECTION!\nLook carefully and try again.";

            StartCoroutine(ShowFeedback(false));

            Debug.Log("Wrong direction! Try again.");
        }

        signSelectionPanel.SetActive(false);
    }

    private IEnumerator ShowFeedback(bool correct)
    {
        answerProcessing = true;

        if (correct)
        {
            correctAnswerPanel.SetActive(true);

            if (correctAnswerSound != null)
                correctAnswerSound.Play();
        }
        else
        {
            wrongAnswerPanel.SetActive(true);

            if (wrongAnswerSound != null)
                wrongAnswerSound.Play();
        }

        yield return new WaitForSeconds(3f);

        correctAnswerPanel.SetActive(false);
        wrongAnswerPanel.SetActive(false);

        // Show completion screen after third correct clue
        if (correct && cluesFound >= totalClues)
        {
            Debug.Log("Level 1 Completed!");

            if (completionBackground != null)
            {
                completionBackground.SetActive(true);
            }

            if (level1CompletionPanel != null)
            {
                level1CompletionPanel.SetActive(true);
            }

            if (completionMusic != null)
            {
                completionMusic.Play();
            }
        }

        answerProcessing = false;
    }

    
    // Return to Main Menu and open Level Selection
    private void OnContinueClicked()
    {
        if (completionMusic != null)
            completionMusic.Stop();

        MainMenuController.openLevelSelectionOnLoad = true;

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
