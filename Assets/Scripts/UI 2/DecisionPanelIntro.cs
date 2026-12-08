using System.Collections;
using UnityEngine;

public class DecisionPanelIntro : MonoBehaviour
{
    [Header("Objects to animate")]
    [SerializeField] private RectTransform character;
    [SerializeField] private RectTransform card;

    [Header("Character entrance")]
    [SerializeField] private float characterOffsetBelow = 500f;
    [SerializeField] private float characterDuration = 0.6f;

    [Header("Card appearance")]
    [SerializeField] private float cardDuration = 0.35f;
    [SerializeField] private float cardStartScale = 0.8f;

    private bool hasPlayed;
    private Coroutine introCoroutine;

    private Vector2 characterRestPosition;
    private Vector3 cardRestScale;

    private void Awake()
    {
        if (character != null)
            characterRestPosition = character.anchoredPosition;

        if (card != null)
            cardRestScale = card.localScale;
    }

    public void PlayIntroOnce()
    {
        if (hasPlayed)
            return;

        hasPlayed = true;

        if (introCoroutine != null)
            StopCoroutine(introCoroutine);

        introCoroutine = StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        if (character != null)
            character.anchoredPosition = characterRestPosition
                + Vector2.down * characterOffsetBelow;

        if (card != null)
            card.localScale = cardRestScale * cardStartScale;

        float elapsed = 0f;
        float duration = Mathf.Max(characterDuration, cardDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            if (character != null && characterDuration > 0f)
            {
                float t = Mathf.Clamp01(elapsed / characterDuration);
                t = Mathf.SmoothStep(0f, 1f, t);

                character.anchoredPosition = Vector2.Lerp(
                    characterRestPosition + Vector2.down * characterOffsetBelow,
                    characterRestPosition,
                    t
                );
            }

            if (card != null && cardDuration > 0f)
            {
                float t = Mathf.Clamp01(elapsed / cardDuration);
                t = Mathf.SmoothStep(0f, 1f, t);

                float scale = Mathf.Lerp(cardStartScale, 1f, t);
                card.localScale = cardRestScale * scale;
            }

            yield return null;
        }

        if (character != null)
            character.anchoredPosition = characterRestPosition;

        if (card != null)
            card.localScale = cardRestScale;

        introCoroutine = null;
    }
}