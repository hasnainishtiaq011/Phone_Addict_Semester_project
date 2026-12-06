
using UnityEngine;

public class SliderHoverEffect : MonoBehaviour
{
    private Vector3 originalScale;
    private Vector3 targetScale;

    public float hoverScale = 1.05f;
    public float animationSpeed = 10f;

    void Start()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.deltaTime * animationSpeed
        );
    }

    public void PointerEnter()
    {
        targetScale = originalScale * hoverScale;
    }

    public void PointerExit()
    {
        targetScale = originalScale;
    }
}
