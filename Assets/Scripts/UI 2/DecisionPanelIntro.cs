using System.Collections;
using UnityEngine;

public class DecisionPanelIntro : MonoBehaviour
{
    [Header("Character to animate")]
    [SerializeField] private RectTransform character;

    [Header("Entrance motion")]
    [Tooltip("How far below the resting position the character starts.")]
    [SerializeField] private float startOffsetBelow = 300f;

    [Tooltip("Time taken to rise into place.")]
    [SerializeField] private float riseDuration = 0.7f;

    private bool hasPlayed;
    private Vector2 restingPosition;

    private void Awake()
    {
        if (character != null)
            restingPosition = character.anchoredPosition;
    }

    private void OnEnable()
    {
        if (hasPlayed)
            return;

        if (character == null)
        {
            Debug.LogWarning(
                "Assign the character RectTransform in DecisionPanelIntro.",
                this
            );
            return;
        }

        hasPlayed = true;
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        Vector2 startPosition =
            restingPosition + Vector2.down * startOffsetBelow;

        character.anchoredPosition = startPosition;

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, riseDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Ease out smoothly as the character reaches its resting position.
            float easedT = 1f - Mathf.Pow(1f - t, 3f);

            character.anchoredPosition =
                Vector2.LerpUnclamped(startPosition, restingPosition, easedT);

            yield return null;
        }

        character.anchoredPosition = restingPosition;
    }
}
