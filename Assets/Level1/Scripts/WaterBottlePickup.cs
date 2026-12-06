
using UnityEngine;
using TMPro;
using System.Collections;

public class WaterBottlePickup : MonoBehaviour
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
                notificationText.text = "Press E to collect the water bottle";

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
            StartCoroutine(CollectBottle());
        }
    }

    private IEnumerator CollectBottle()
    {
        isCollected = true;

        if (notificationText != null)
            notificationText.text = "Water bottle collected!";

        if (itemCollectionHUD != null)
            itemCollectionHUD.CollectItem();

        if (pickupAudio != null)
            pickupAudio.Play();

        Collider bottleCollider = GetComponent<Collider>();
        if (bottleCollider != null)
            bottleCollider.enabled = false;

        yield return new WaitForSeconds(1.5f);

        if (notificationPanel != null)
            notificationPanel.alpha = 0f;

        Destroy(gameObject);
    }
}
