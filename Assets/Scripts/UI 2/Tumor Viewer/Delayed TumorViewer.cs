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

    [Header("Fade Settings")]
    [SerializeField] private float delaySeconds = 1f;
    [SerializeField] private float fadeDuration = 0.5f;

    private CanvasGroup backgroundCanvasGroup;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (cardBackground != null)
        {
            backgroundCanvasGroup = cardBackground.GetComponent<CanvasGroup>();

            if (backgroundCanvasGroup == null)
                backgroundCanvasGroup = cardBackground.gameObject.AddComponent<CanvasGroup>();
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

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        // Keep the border visible; start only the background transparent.
        if (backgroundCanvasGroup != null)
            backgroundCanvasGroup.alpha = 0f;

        fadeCoroutine = StartCoroutine(FadeInBackground());
    }

    private void OnDisable()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
    }

    private IEnumerator FadeInBackground()
    {
        yield return new WaitForSeconds(delaySeconds);

        if (backgroundCanvasGroup == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = fadeDuration > 0f
                ? Mathf.Clamp01(elapsed / fadeDuration)
                : 1f;

            backgroundCanvasGroup.alpha = Mathf.SmoothStep(0f, 1f, progress);
            yield return null;
        }

        backgroundCanvasGroup.alpha = 1f;
        fadeCoroutine = null;
    }
}