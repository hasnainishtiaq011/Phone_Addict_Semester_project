
using UnityEngine;
using System.Collections;

public class RayyanIntro : MonoBehaviour
{
    [Header("Rayyan")]
    public Animator rayyanAnimator;
    public RuntimeAnimatorController introController;
    public RuntimeAnimatorController movementController;
    public MonoBehaviour rayyanMovement;
    public Transform standPoint;

    [Header("Camera")]
    public CameraFollow cameraFollow;

    [Header("Room Lighting")]
    public Light sunLight;
    public Light fillLight;

    [Header("Morning Lighting")]
    public Color morningSunColor = new Color(1f, 0.929f, 0.831f);
    public float morningSunIntensity = 1.15f;

    public Color morningFillColor = new Color(0.859f, 0.878f, 1f);
    public float morningFillIntensity = 0.42f;

    [Header("Night Lighting")]
    public Color nightSunColor = new Color(0.325f, 0.420f, 0.604f);
    public float nightSunIntensity = 0.15f;

    public Color nightFillColor = new Color(0.149f, 0.231f, 0.408f);
    public float nightFillIntensity = 0.08f;

    [Header("Ambient Lighting")]
    public float morningAmbientIntensity = 1f;
    public float nightAmbientIntensity = 0.15f;

    public Color morningAmbientColor = new Color(0.85f, 0.85f, 0.85f);
    public Color nightAmbientColor = new Color(0.149f, 0.231f, 0.408f);

    [Header("Fade Screen")]
    public CanvasGroup fadeGroup;
    public float fadeDuration = 2.5f;

    [Header("Intro Timing")]
    public float lyingDuration = 30f;

    [Header("Alarm")]
    public AudioSource alarmAudio;
    [Header("Notification")]
public SingleNotification singleNotification;

    private void Start()
    {
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        // Disable player movement during the intro.
        rayyanMovement.enabled = false;

        // Disable camera follow during the cinematic.
        if (cameraFollow != null)
            cameraFollow.enabled = false;

        // Start with a black screen.
        fadeGroup.alpha = 1f;

        // Set the room to night lighting.
        SetNightLighting();

        // Switch to the intro animator.
        rayyanAnimator.runtimeAnimatorController = introController;

        yield return null;

        // Play Rayyan sleeping animation.
        rayyanAnimator.Play("Lying Idle", 0, 0f);

        // Start the alarm only if its AudioSource is enabled.
        if (alarmAudio != null &&
            alarmAudio.enabled &&
            alarmAudio.gameObject.activeInHierarchy)
        {
            alarmAudio.Play();
        }

        // Fade in to reveal the dark bedroom.
        yield return StartCoroutine(Fade(1f, 0f));

        // Keep Rayyan sleeping while the alarm rings.
        yield return new WaitForSeconds(lyingDuration);

        // Fade to black before Rayyan gets up.
        yield return StartCoroutine(Fade(0f, 1f));

        // Restore morning lighting while the screen is black.
        SetMorningLighting();

        // Move Rayyan beside the bed.
        rayyanAnimator.transform.position = standPoint.position;
        rayyanAnimator.transform.rotation = standPoint.rotation;

        // Play the getting-up animation.
        rayyanAnimator.Play("Getting Up", 0, 0f);

        // Wait until Getting Up state starts.
        while (!rayyanAnimator.GetCurrentAnimatorStateInfo(0)
            .IsName("Base Layer.Getting Up"))
        {
            yield return null;
        }

        // Wait until the getting-up animation finishes.
        while (rayyanAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        // Stop the alarm.
        if (alarmAudio != null && alarmAudio.isPlaying)
        {
            alarmAudio.Stop();
        }

        // Restore the normal movement animator.
        rayyanAnimator.runtimeAnimatorController = movementController;

        // Allow Unity to initialize the movement controller.
        yield return null;

        // Reset movement animation speed.
        rayyanAnimator.SetFloat("Speed", 0f);

        // Fade in to reveal the bright morning bedroom.
        yield return StartCoroutine(Fade(1f, 0f));

        // Enable player movement.
        rayyanMovement.enabled = true;
        // Show the phone notification.
if (singleNotification != null)
{
    yield return StartCoroutine(singleNotification.ShowNotification());
}
        // Enable camera follow.
        if (cameraFollow != null)
            cameraFollow.enabled = true;

        fadeGroup.alpha = 0f;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            fadeGroup.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        fadeGroup.alpha = endAlpha;
    }

    private void SetNightLighting()
    {
        if (sunLight != null)
        {
            sunLight.color = nightSunColor;
            sunLight.intensity = nightSunIntensity;
        }

        if (fillLight != null)
        {
            fillLight.color = nightFillColor;
            fillLight.intensity = nightFillIntensity;
        }

        RenderSettings.ambientIntensity = nightAmbientIntensity;
        RenderSettings.ambientLight = nightAmbientColor;
    }

    private void SetMorningLighting()
    {
        if (sunLight != null)
        {
            sunLight.color = morningSunColor;
            sunLight.intensity = morningSunIntensity;
        }

        if (fillLight != null)
        {
            fillLight.color = morningFillColor;
            fillLight.intensity = morningFillIntensity;
        }

        RenderSettings.ambientIntensity = morningAmbientIntensity;
        RenderSettings.ambientLight = morningAmbientColor;
    }
}
