
using System.Collections;
using UnityEngine;
using TMPro;

public class Level1HUDController : MonoBehaviour
{
    [Header("Battery")]
    public TMP_Text batteryPercentageText;

    [Header("Objective")]
    public TMP_Text objectiveDescriptionText;

    [Header("Clue Progress")]
    public TMP_Text clueProgressCountText;

    [Header("Interaction Prompt")]
    public GameObject interactionPromptPanel;
    public TMP_Text interactionPromptText;

    [Header("Low Battery Warning")]
    public GameObject lowBatteryWarningPanel;
    public AudioSource lowBatteryWarningSound;

    [Header("Phone Dead Message")]
    public GameObject phoneDeadPanel;
    public TMP_Text phoneDeadText;

    private int cluesFound = 0;
    private int totalClues = 3;

    private void Start()
    {
        UpdateClueCount();

        SetBattery(3);

        if (interactionPromptPanel != null)
            interactionPromptPanel.SetActive(false);

        if (lowBatteryWarningPanel != null)
            lowBatteryWarningPanel.SetActive(false);

        if (phoneDeadPanel != null)
            phoneDeadPanel.SetActive(false);

        StartCoroutine(BatteryWarningSequence());
    }

    private IEnumerator BatteryWarningSequence()
    {
        // Show warning and play sound
        lowBatteryWarningPanel.SetActive(true);

        if (lowBatteryWarningSound != null)
            lowBatteryWarningSound.Play();

        // Blink warning for 4 seconds
        float elapsed = 0f;
        float blinkTimer = 0f;
        bool visible = true;

        while (elapsed < 4f)
        {
            elapsed += Time.deltaTime;
            blinkTimer += Time.deltaTime;

            if (blinkTimer >= 0.5f)
            {
                visible = !visible;
                lowBatteryWarningPanel.SetActive(visible);
                blinkTimer = 0f;
            }

            // Battery decreases during warning
            if (elapsed >= 1f && elapsed < 2f)
                SetBattery(2);
            else if (elapsed >= 2f && elapsed < 3f)
                SetBattery(1);
            else if (elapsed >= 3f)
                SetBattery(0);

            yield return null;
        }

        // Hide warning
        lowBatteryWarningPanel.SetActive(false);

// Stop repeating warning sound
if (lowBatteryWarningSound != null)
    lowBatteryWarningSound.Stop();

SetBattery(0);

        // Show phone dead message
        if (phoneDeadPanel != null)
            phoneDeadPanel.SetActive(true);

        if (phoneDeadText != null)
            phoneDeadText.text =
                "PHONE BATTERY DEAD!\nMaps are no longer available.";

        yield return new WaitForSeconds(3f);

        if (phoneDeadPanel != null)
            phoneDeadPanel.SetActive(false);

        SetObjective("Follow the road signs and find the correct route.");
    }

    public void SetBattery(int percentage)
    {
        if (batteryPercentageText != null)
            batteryPercentageText.text = percentage + "%";
    }

    public void SetObjective(string objective)
    {
        if (objectiveDescriptionText != null)
            objectiveDescriptionText.text = objective;
    }

    public void AddClue()
    {
        if (cluesFound < totalClues)
        {
            cluesFound++;
            UpdateClueCount();
        }
    }

    private void UpdateClueCount()
    {
        if (clueProgressCountText != null)
            clueProgressCountText.text =
                cluesFound + " / " + totalClues;
    }

    public void ShowInteractionPrompt(string message)
    {
        if (interactionPromptPanel != null)
            interactionPromptPanel.SetActive(true);

        if (interactionPromptText != null)
            interactionPromptText.text = message;
    }

    public void HideInteractionPrompt()
    {
        if (interactionPromptPanel != null)
            interactionPromptPanel.SetActive(false);
    }
}
