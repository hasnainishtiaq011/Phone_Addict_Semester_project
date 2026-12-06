
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GateSceneTransitionController : MonoBehaviour
{
    public static GateSceneTransitionController Instance;

    public CanvasGroup fadeGroup;
    public float fadeDuration = 3f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void GoToOutside()
    {
        StartCoroutine(TransitionToOutside());
    }

    private IEnumerator TransitionToOutside()
    {
        // Fade to black
        yield return StartCoroutine(Fade(1f));

        // Load outside scene
        SceneManager.LoadScene("Level1_Outside");

        yield return null;

        // Move Rayyan to the outside spawn point
        GameObject player = GameObject.Find("Rayyan_New");
        GameObject spawnPoint = GameObject.Find("RayyanSpawnPoint");

        if (player != null && spawnPoint != null)
        {
            CharacterController controller =
                player.GetComponent<CharacterController>();

            if (controller != null)
                controller.enabled = false;

            player.transform.SetPositionAndRotation(
                spawnPoint.transform.position,
                spawnPoint.transform.rotation
            );

            if (controller != null)
                controller.enabled = true;
        }

        // Fade from black
        yield return StartCoroutine(Fade(0f));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
    }
}
