using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TumorViewerController : MonoBehaviour
{
    [Header("Panel to Slide")]
    [SerializeField] private RectTransform panel;

    [Header("Hotspot Buttons")]
    [SerializeField] private GameObject hotspotButtonGroup;
    [SerializeField] private float hotspotDelaySeconds = 2f;

    [Header("Card")]
    [SerializeField] private RectTransform cardBorder;
    [SerializeField] private RectTransform cardBackground;
    [SerializeField] private Image imageSlot;
    [SerializeField] private Sprite tumorImage;

    [Header("Interactive Text")]
    [SerializeField] private TMP_Text interactiveText;
    [TextArea]
    [SerializeField] private string textToDisplay;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDelaySeconds = 1f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Slide Settings")]
    [SerializeField] private float slideDistance = 300f;
    [SerializeField] private float slideDuration = 0.5f;

    private Vector2 panelOriginalPosition;
    private CanvasGroup backgroundCanvasGroup;
    private Coroutine fadeCoroutine;
    private Coroutine slideCoroutine;
    private Coroutine hotspotCoroutine;
    private bool hasSlidIn;

    private void Awake()
    {
        if (panel != null)
            panelOriginalPosition = panel.anchoredPosition;

        if (cardBackground != null)
        {
            backgroundCanvasGroup = cardBackground.GetComponent<CanvasGroup>();

            if (backgroundCanvasGroup == null)
                backgroundCanvasGroup =
                    cardBackground.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        if (panel == null)
        {
            Debug.LogError("Assign the Panel RectTransform.", this);
            return;
        }

        StopRunningCoroutines();
        hasSlidIn = false;

        // Begin with the panel off-screen and the card background transparent.
        panel.anchoredPosition = OffscreenPosition();

        if (backgroundCanvasGroup != null)
            backgroundCanvasGroup.alpha = 0f;

        if (imageSlot != null && tumorImage != null)
        {
            imageSlot.sprite = tumorImage;
            imageSlot.enabled = true;
        }

        if (interactiveText != null)
            interactiveText.text = textToDisplay;

        if (cardBorder == null || cardBackground == null)
            Debug.LogError("Assign both Card Border and Card Background.", this);

        if (hotspotButtonGroup != null)
        {
            hotspotButtonGroup.SetActive(false);
            hotspotCoroutine = StartCoroutine(ShowHotspotsAfterDelay());
        }

        fadeCoroutine = StartCoroutine(FadeInBackground());
    }

    private void OnDisable()
    {
        StopRunningCoroutines();
    }

    private IEnumerator FadeInBackground()
    {
        if (fadeDelaySeconds > 0f)
            yield return new WaitForSeconds(fadeDelaySeconds);

        if (backgroundCanvasGroup != null)
        {
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float progress = fadeDuration > 0f
                    ? Mathf.Clamp01(elapsed / fadeDuration)
                    : 1f;

                backgroundCanvasGroup.alpha =
                    Mathf.SmoothStep(0f, 1f, progress);

                yield return null;
            }

            backgroundCanvasGroup.alpha = 1f;
        }

        fadeCoroutine = null;

        // Slide the panel in immediately after the background fade completes.
        if (!hasSlidIn)
        {
            hasSlidIn = true;
            slideCoroutine = StartCoroutine(SlidePanelIn());
        }
    }

    private IEnumerator SlidePanelIn()
    {
        Vector2 startPosition = panel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float progress = slideDuration > 0f
                ? Mathf.Clamp01(elapsed / slideDuration)
                : 1f;

            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
            panel.anchoredPosition =
                Vector2.Lerp(startPosition, panelOriginalPosition, easedProgress);

            yield return null;
        }

        panel.anchoredPosition = panelOriginalPosition;
        slideCoroutine = null;
    }

    private IEnumerator ShowHotspotsAfterDelay()
    {
        if (hotspotDelaySeconds > 0f)
            yield return new WaitForSeconds(hotspotDelaySeconds);

        if (hotspotButtonGroup != null)
            hotspotButtonGroup.SetActive(true);

        hotspotCoroutine = null;
    }

    private Vector2 OffscreenPosition()
    {
        return panelOriginalPosition + Vector2.left * slideDistance;
    }

    private void StopRunningCoroutines()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
            slideCoroutine = null;
        }

        if (hotspotCoroutine != null)
        {
            StopCoroutine(hotspotCoroutine);
            hotspotCoroutine = null;
        }
    }
}