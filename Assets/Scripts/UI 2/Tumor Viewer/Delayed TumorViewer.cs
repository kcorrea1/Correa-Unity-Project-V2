using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DelayedTumorViewer : MonoBehaviour
{
    [Header("Card RectTransforms")]
    [SerializeField] private RectTransform cardBorder;
    [SerializeField] private RectTransform cardBackground;

    [Header("Card Image")]
    [SerializeField] private Image imageSlot;
    [SerializeField] private Sprite tumorImage;

    [Header("Interactive Text")]
    [SerializeField] private TMP_Text interactiveText;
    [TextArea]
    [SerializeField] private string textToDisplay;

    [Header("Animation")]
    [SerializeField] private float delaySeconds = 1f;
    [SerializeField] private float slideDuration = 0.5f;
    [SerializeField] private float expandDuration = 0.5f;
    [SerializeField] private float startingWidth = 2f;
    [SerializeField] private float slideDownDistance = 200f;

    private float cardBorderOriginalWidth;
    private float cardBackgroundOriginalWidth;
    private Vector2 cardBorderOriginalPosition;
    private Vector2 cardBackgroundOriginalPosition;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (cardBorder != null)
        {
            cardBorderOriginalWidth = cardBorder.rect.width;
            cardBorderOriginalPosition = cardBorder.anchoredPosition;
        }

        if (cardBackground != null)
        {
            cardBackgroundOriginalWidth = cardBackground.rect.width;
            cardBackgroundOriginalPosition = cardBackground.anchoredPosition;
        }
    }

    private void OnEnable()
    {
        if (cardBorder == null || cardBackground == null)
        {
            Debug.LogError("Assign both Card Border and Card Background.", this);
            return;
        }

        if (imageSlot != null && tumorImage != null)
        {
            imageSlot.sprite = tumorImage;
            imageSlot.enabled = true;
        }

        if (interactiveText != null)
            interactiveText.text = textToDisplay;

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        SetWidth(cardBorder, startingWidth);
        SetWidth(cardBackground, startingWidth);

        cardBorder.anchoredPosition =
            cardBorderOriginalPosition + Vector2.up * slideDownDistance;
        cardBackground.anchoredPosition =
            cardBackgroundOriginalPosition + Vector2.up * slideDownDistance;

        animationCoroutine = StartCoroutine(AnimateCard());
    }

    private void OnDisable()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private IEnumerator AnimateCard()
    {
        yield return new WaitForSeconds(delaySeconds);

        // Slide down while the card remains narrow.
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / slideDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            cardBorder.anchoredPosition = Vector2.Lerp(
                cardBorderOriginalPosition + Vector2.up * slideDownDistance,
                cardBorderOriginalPosition,
                easedProgress);

            cardBackground.anchoredPosition = Vector2.Lerp(
                cardBackgroundOriginalPosition + Vector2.up * slideDownDistance,
                cardBackgroundOriginalPosition,
                easedProgress);

            yield return null;
        }

        cardBorder.anchoredPosition = cardBorderOriginalPosition;
        cardBackground.anchoredPosition = cardBackgroundOriginalPosition;

        // Expand after reaching the final position.
        elapsed = 0f;

        while (elapsed < expandDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / expandDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            SetWidth(cardBorder,
                Mathf.Lerp(startingWidth, cardBorderOriginalWidth, easedProgress));
            SetWidth(cardBackground,
                Mathf.Lerp(startingWidth, cardBackgroundOriginalWidth, easedProgress));

            yield return null;
        }

        SetWidth(cardBorder, cardBorderOriginalWidth);
        SetWidth(cardBackground, cardBackgroundOriginalWidth);
        animationCoroutine = null;
    }

    private static void SetWidth(RectTransform target, float width)
    {
        Vector2 size = target.sizeDelta;
        size.x = width;
        target.sizeDelta = size;
    }
}