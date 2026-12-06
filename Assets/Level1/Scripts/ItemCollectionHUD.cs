
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ItemCollectionHUD : MonoBehaviour
{
    [Header("HUD References")]
    public CanvasGroup hudCanvasGroup;
    public TMP_Text collectionCounter;
    public Image progressFill;

    [Header("Next Objective Notification")]
    public CanvasGroup objectivePanel;
    public TMP_Text objectiveText;
    public AudioSource objectiveAudio;

    [Header("Settings")]
    public int totalItems = 2;
    public float fadeDuration = 0.4f;

    private int collectedItems = 0;
    private bool hudShown = false;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        hudCanvasGroup.alpha = 0f;
        hudCanvasGroup.interactable = false;
        hudCanvasGroup.blocksRaycasts = false;

        collectionCounter.text = "0/" + totalItems;
        progressFill.fillAmount = 0f;

        if (objectivePanel != null)
        {
            objectivePanel.alpha = 0f;
            objectivePanel.interactable = false;
            objectivePanel.blocksRaycasts = false;
        }
    }

    public void ShowHUD()
    {
        if (hudShown)
            return;

        hudShown = true;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeHUD(1f));
    }

    public void CollectItem()
    {
        if (!hudShown || collectedItems >= totalItems)
            return;

        collectedItems++;

        collectionCounter.text =
            collectedItems + "/" + totalItems;

        progressFill.fillAmount =
            (float)collectedItems / totalItems;

        if (collectedItems >= totalItems)
        {
            ShowNextObjective();

            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);

            fadeCoroutine = StartCoroutine(HideHUDAfterDelay());
        }
    }

    
private void ShowNextObjective()
{
    if (objectivePanel != null)
        objectivePanel.alpha = 1f;

    if (objectiveText != null)
    {
        objectiveText.text =
            "You're ready to go!\n" +
            "Head outside through the main entrance!";

        objectiveText.alignment = TextAlignmentOptions.Center;
    }

    if (objectiveAudio != null)
        objectiveAudio.Play();

    StartCoroutine(HideObjectiveAfterDelay());
}

private IEnumerator HideObjectiveAfterDelay()
{
    yield return new WaitForSeconds(7f);

    if (objectivePanel == null)
        yield break;

    float elapsed = 0f;
    float startAlpha = objectivePanel.alpha;

    while (elapsed < fadeDuration)
    {
        elapsed += Time.deltaTime;

        objectivePanel.alpha = Mathf.Lerp(
            startAlpha,
            0f,
            elapsed / fadeDuration
        );

        yield return null;
    }

    objectivePanel.alpha = 0f;
}

    private IEnumerator HideHUDAfterDelay()
    {
        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(FadeHUD(0f));
    }

    private IEnumerator FadeHUD(float targetAlpha)
    {
        float startAlpha = hudCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            hudCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        hudCanvasGroup.alpha = targetAlpha;
    }
}
