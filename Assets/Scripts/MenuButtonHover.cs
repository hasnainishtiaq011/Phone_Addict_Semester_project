
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform rectTransform;
    private Image buttonImage;
    private Image glowImage;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Color originalColor;

    private Vector3 targetPosition;
    private Vector3 targetScale;
    private Color targetColor;

    private Color hoverColor;
    private Color glowTargetColor;

    public float animationSpeed = 10f;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        buttonImage = GetComponent<Image>();

        Transform glow = transform.Find("ButtonGlow");

        if (glow != null)
            glowImage = glow.GetComponent<Image>();

        originalPosition = rectTransform.localPosition;
        originalScale = rectTransform.localScale;
        originalColor = buttonImage.color;

        targetPosition = originalPosition;
        targetScale = originalScale;
        targetColor = originalColor;

        ColorUtility.TryParseHtmlString("#203B5C", out hoverColor);
        ColorUtility.TryParseHtmlString("#38DDF8", out glowTargetColor);

        if (glowImage != null)
        {
            Color c = glowTargetColor;
            c.a = 0f;
            glowImage.color = c;
        }
    }

    void Update()
    {
        float smooth = 1f - Mathf.Exp(
            -animationSpeed * Time.unscaledDeltaTime
        );

        rectTransform.localPosition = Vector3.Lerp(
            rectTransform.localPosition,
            targetPosition,
            smooth
        );

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            smooth
        );

        buttonImage.color = Color.Lerp(
            buttonImage.color,
            targetColor,
            smooth
        );

        if (glowImage != null)
        {
            glowImage.color = Color.Lerp(
                glowImage.color,
                glowTargetColor,
                smooth
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetPosition = originalPosition + Vector3.up * 8f;
        targetScale = originalScale * 1.04f;
        targetColor = hoverColor;

        glowTargetColor.a = 0.55f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetPosition = originalPosition;
        targetScale = originalScale;
        targetColor = originalColor;

        glowTargetColor.a = 0f;
    }
}
