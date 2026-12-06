
using UnityEngine;
using TMPro;
using System.Collections;

public class KitchenDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = -90f;
    public float openSpeed = 2f;
    public float interactionDistance = 1.5f;

    [Header("Interaction")]
    public Transform player;
    public Transform interactionPoint;
    public TMP_Text doorPrompt;

    [Header("Door Notification")]
    public CanvasGroup doorNotificationPanel;

    private AudioSource notificationAudio;

    private bool isOpen = false;
    private bool isMoving = false;
    private bool interactionCompleted = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        closedRotation = transform.localRotation;

        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);

        if (doorNotificationPanel != null)
        {
            notificationAudio =
                doorNotificationPanel.GetComponent<AudioSource>();

            doorNotificationPanel.alpha = 0f;
            doorNotificationPanel.interactable = false;
            doorNotificationPanel.blocksRaycasts = false;
        }
    }

    private void Update()
    {
        if (player == null || doorPrompt == null ||
            interactionPoint == null || doorNotificationPanel == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            interactionPoint.position
        );

        bool playerNearby = distance <= interactionDistance;

        if (!playerNearby)
        {
            doorNotificationPanel.alpha = 0f;
            interactionCompleted = false;
            return;
        }

        if (!interactionCompleted && !isMoving)
        {
            if (doorNotificationPanel.alpha <= 0.01f)
            {
                if (notificationAudio != null)
                    notificationAudio.Play();
            }

            doorNotificationPanel.alpha = 1f;

            doorPrompt.text = isOpen
                ? "Press E to close the kitchen door"
                : "Press E to open the kitchen door";

            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(ToggleDoor());
            }
        }
    }

    private IEnumerator ToggleDoor()
    {
        isMoving = true;

        Quaternion targetRotation = isOpen
            ? closedRotation
            : openRotation;

        while (Quaternion.Angle(
            transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * openSpeed
            );

            yield return null;
        }

        transform.localRotation = targetRotation;
        isOpen = !isOpen;

        doorPrompt.text = isOpen
            ? "Kitchen door opened!"
            : "Kitchen door closed!";

        yield return new WaitForSeconds(3f);

        doorNotificationPanel.alpha = 0f;
        interactionCompleted = true;
        isMoving = false;
    }
}
