using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CharacterPopUp : MonoBehaviour
{
    [SerializeField, Min(0f)] private float riseDistance = 20f;
    [SerializeField, Min(0f)] private float overshootDistance = 4f;
    [SerializeField, Min(0.01f)] private float duration = 1.2f;
    [SerializeField, Range(0f, 0.5f)] private float stretch = 0.06f;
    [SerializeField, Min(0.01f)] private float settleDuration = 0.25f;

    [Header("Dialogue")]
    [SerializeField] private GameObject textBox;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(1f)] private float charactersPerSecond = 40f;

    private RectTransform rect;
    private Vector2 restingPosition;
    private Vector3 restingScale;
    private bool hasPlayed;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        restingPosition = rect.anchoredPosition;
        restingScale = rect.localScale;
    }

    private void OnEnable()
    {
        // Reset the text reveal on every visit.
        if (dialogueText != null)
            dialogueText.maxVisibleCharacters = 0;

        if (hasPlayed)
        {
            // Skip the character animation, but type out the current message.
            rect.anchoredPosition = restingPosition;
            rect.localScale = restingScale;

            if (textBox != null)
                textBox.SetActive(true);

            if (dialogueText != null)
                StartCoroutine(TypeDialogue());

            return;
        }

        // Count the first visit even if the player leaves mid-animation.
        hasPlayed = true;

        if (textBox != null)
            textBox.SetActive(false);

        Vector2 startPosition = restingPosition - Vector2.up * riseDistance;
        rect.anchoredPosition = startPosition;
        rect.localScale = restingScale;
        StartCoroutine(Rise(startPosition));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        rect.anchoredPosition = restingPosition;
        rect.localScale = restingScale;
    }

    private IEnumerator Rise(Vector2 startPosition)
    {
        float elapsed = 0f;
        float totalDuration = duration + settleDuration;
        Vector2 peakPosition = restingPosition + Vector2.up * overshootDistance;

        while (elapsed < totalDuration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;

            float stretchAmount;

            if (elapsed < duration)
            {
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                rect.anchoredPosition = Vector2.Lerp(startPosition, peakPosition, eased);
                stretchAmount = Mathf.SmoothStep(0f, 1f, t);
            }
            else
            {
                float t = Mathf.Clamp01((elapsed - duration) / settleDuration);
                float eased = Mathf.SmoothStep(0f, 1f, t);
                rect.anchoredPosition = Vector2.Lerp(peakPosition, restingPosition, eased);
                stretchAmount = 1f - eased;
            }

            float heightMultiplier = 1f + stretch * stretchAmount;
            rect.localScale = new Vector3(
                restingScale.x / heightMultiplier,
                restingScale.y * heightMultiplier,
                restingScale.z
            );
        }

        rect.anchoredPosition = restingPosition;
        rect.localScale = restingScale;

        if (textBox != null)
            textBox.SetActive(true);

        if (dialogueText != null)
            yield return TypeDialogue();
    }

    private IEnumerator TypeDialogue()
    {
        dialogueText.ForceMeshUpdate();
        int totalCharacters = dialogueText.textInfo.characterCount;
        float elapsed = 0f;

        while (dialogueText.maxVisibleCharacters < totalCharacters)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;

            dialogueText.maxVisibleCharacters = Mathf.Min(
                totalCharacters,
                Mathf.FloorToInt(elapsed * charactersPerSecond)
            );
        }
    }
}