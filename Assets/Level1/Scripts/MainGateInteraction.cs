
using UnityEngine;
using TMPro;

public class MainGateInteraction : MonoBehaviour
{
    public GameObject doorPrompt;
    public TMP_Text promptText;
    public AudioSource notificationSound;

    private bool playerNearGate;

    private void Start()
    {
        if (doorPrompt != null)
            doorPrompt.SetActive(false);

        if (promptText != null)
            promptText.text = "Press E to Open Gate";
    }

    private void Update()
    {
        if (playerNearGate && Input.GetKeyDown(KeyCode.E))
        {
            if (GateSceneTransitionController.Instance != null)
            {
                doorPrompt.SetActive(false);
                GateSceneTransitionController.Instance.GoToOutside();
            }
            else
            {
                Debug.LogError("Gate transition manager not found!");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the gate trigger: " + other.name);
        if (other.CompareTag("Player"))
        {
            playerNearGate = true;

            if (doorPrompt != null)
    doorPrompt.SetActive(true);

if (notificationSound != null)
    notificationSound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearGate = false;

            if (doorPrompt != null)
                doorPrompt.SetActive(false);
        }
    }
}
