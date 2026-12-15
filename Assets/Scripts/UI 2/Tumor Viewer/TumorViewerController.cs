using System.Collections;
using UnityEngine;

public class TumorViewerController : MonoBehaviour
{
    [Header("Panel to Slide")]
    [SerializeField] private RectTransform panel;

    [Header("Hotspot Buttons")]
    [SerializeField] private GameObject hotspotButtonGroup;
    [SerializeField] private float hotspotDelaySeconds = 2f;

    [Header("Slide Settings")]
    [SerializeField] private float delaySeconds = 2f;
    [SerializeField] private float slideDistance = 300f;
    [SerializeField] private float slideDuration = 0.5f;

    private Vector2 originalPosition;
    private Coroutine slideCoroutine;
    private Coroutine hotspotCoroutine;

    private void Awake()
    {
        if (panel != null)
            originalPosition = panel.anchoredPosition;

        if (hotspotButtonGroup != null)
            hotspotButtonGroup.SetActive(false);
    }

    private void OnEnable()
    {
        if (panel == null)
        {
            Debug.LogError("Assign the panel RectTransform in the Inspector.", this);
            return;
        }

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        if (hotspotCoroutine != null)
            StopCoroutine(hotspotCoroutine);

        // Reset the panel position and hide the hotspot group each time this object is enabled.
        panel.anchoredPosition =
            originalPosition + Vector2.left * slideDistance;

        if (hotspotButtonGroup != null)
            hotspotButtonGroup.SetActive(false);

        slideCoroutine = StartCoroutine(SlideInAfterDelay());
        hotspotCoroutine = StartCoroutine(ShowHotspotsAfterDelay());
    }

    private void OnDisable()
    {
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

    private IEnumerator SlideInAfterDelay()
    {
        yield return new WaitForSeconds(delaySeconds);

        Vector2 startPosition = panel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / slideDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            panel.anchoredPosition =
                Vector2.Lerp(startPosition, originalPosition, easedProgress);

            yield return null;
        }

        panel.anchoredPosition = originalPosition;
        slideCoroutine = null;
    }

    private IEnumerator ShowHotspotsAfterDelay()
    {
        yield return new WaitForSeconds(hotspotDelaySeconds);

        if (hotspotButtonGroup != null)
            hotspotButtonGroup.SetActive(true);

        hotspotCoroutine = null;
    }
}