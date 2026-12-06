
using UnityEngine;

public class RoadSignInteraction : MonoBehaviour
{
    public enum SignDirection
    {
        Left,
        Right
    }

    [Header("Correct Direction")]
    public SignDirection correctDirection;
    public bool isSolved = false;

    private void OnTriggerEnter(Collider other)
    {
                Debug.Log("Trigger detected: " + other.name);

        if (other.CompareTag("Player") && !isSolved)
{
            if (RoadSignManager.Instance != null)
            {
                RoadSignManager.Instance.SetCurrentSign(this);
                Debug.Log("Rayyan is near a road sign. Press E.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (RoadSignManager.Instance != null)
            {
                RoadSignManager.Instance.ClearCurrentSign(this);
            }
        }
    }
}
