
using UnityEngine;
using TMPro;
using System.Collections;

public class LunchBoxPickup : MonoBehaviour
{
    [Header("Collection HUD")]
    public ItemCollectionHUD itemCollectionHUD;

    [Header("Pickup Notification")]
    public CanvasGroup notificationPanel;
    public TMP_Text notificationText;
    public AudioSource notificationAudio;
    public AudioSource pickupAudio;

    private bool playerNearby = false;
    private bool isCollected = false;

    private void Start()
    {
        if (notificationPanel != null)
        {
            notificationPanel.alpha = 0f;
            notificationPanel.interactable = false;
            notificationPanel.blocksRaycasts = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            playerNearby = true;

            if (notificationPanel != null)
                notificationPanel.alpha = 1f;

            if (notificationText != null)
                notificationText.text = "Press E to collect the lunch box";

            if (notificationAudio != null)
                notificationAudio.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (!isCollected && notificationPanel != null)
                notificationPanel.alpha = 0f;
        }
    }

    private void Update()
    {
        if (playerNearby && !isCollected &&
            Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(CollectLunchBox());
        }
    }

    private IEnumerator CollectLunchBox()
    {
        isCollected = true;

       if (notificationPanel != null)
    notificationPanel.alpha = 0f;

        if (itemCollectionHUD != null)
            itemCollectionHUD.CollectItem();

        if (pickupAudio != null)
            pickupAudio.Play();

        Collider boxCollider = GetComponent<Collider>();
        if (boxCollider != null)
            boxCollider.enabled = false;

        yield return new WaitForSeconds(1.5f);

        if (notificationPanel != null)
            notificationPanel.alpha = 0f;

        Destroy(gameObject);
    }
}
