
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SingleNotification : MonoBehaviour
{
    [Header("Notification UI")]
    public CanvasGroup notificationPanel;
    public Image progressFill;

    [Header("Notification Settings")]
    public float displayDuration = 5f;

    [Header("Sound")]
    public AudioSource notificationAudio;

    public IEnumerator ShowNotification()
    {
        notificationPanel.gameObject.SetActive(true);
        notificationPanel.alpha = 1f;

        if (notificationAudio != null)
            notificationAudio.Play();

        progressFill.fillAmount = 1f;

        float elapsed = 0f;

        while (elapsed < displayDuration)
        {
            elapsed += Time.deltaTime;
            progressFill.fillAmount = 1f - (elapsed / displayDuration);
            yield return null;
        }

        notificationPanel.alpha = 0f;
    }
}
