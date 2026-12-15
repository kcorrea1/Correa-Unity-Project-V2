using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIConfetti : MonoBehaviour
{
    [Header("Confetti")]
    [SerializeField] private Sprite[] confettiSprites;
    [SerializeField] private int piecesPerBurst = 35;
    [SerializeField] private float spreadSpeed = 350f;
    [SerializeField] private float gravity = 500f;
    [SerializeField] private float lifetime = 1.5f;
    [SerializeField] private Vector2 pieceSize = new Vector2(10f, 18f);
    [SerializeField] private float emissionRadius = 40f;

    [SerializeField] private Color[] colors =
    {
        Color.magenta,
        Color.yellow,
        Color.cyan,
        Color.green,
        Color.white
    };

    [Header("Emitter Positions")]
    [SerializeField] private RectTransform[] emitters;

    /// <summary>
    /// Bursts from all emitters assigned in the Inspector.
    /// </summary>
    public void Play()
    {
        if (!HasConfettiSprites())
            return;

        if (emitters == null || emitters.Length == 0)
        {
            Debug.LogWarning("UIConfetti: Add at least one emitter.");
            return;
        }

        foreach (RectTransform emitter in emitters)
        {
            if (emitter != null)
                BurstFrom(emitter);
        }
    }

    /// <summary>
    /// Bursts from a specific UI RectTransform, such as the selected tile.
    /// </summary>
    public void PlayAt(RectTransform emitter)
    {
        if (!HasConfettiSprites())
            return;

        if (emitter == null)
        {
            Debug.LogWarning("UIConfetti: The emitter passed to PlayAt is missing.");
            return;
        }

        BurstFrom(emitter);
    }

    private bool HasConfettiSprites()
    {
        if (confettiSprites == null || confettiSprites.Length == 0)
        {
            Debug.LogError("UIConfetti: Add at least one confetti sprite.");
            return false;
        }

        return true;
    }

    private void BurstFrom(RectTransform emitter)
    {
        RectTransform canvasRect = GetComponent<RectTransform>();

        if (canvasRect == null)
        {
            Debug.LogError(
                "UIConfetti needs to be on a UI object with a RectTransform."
            );
            return;
        }

        Camera uiCamera = null;
        Canvas canvas = GetComponentInParent<Canvas>();

        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = canvas.worldCamera;

        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(uiCamera, emitter.position);

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPosition,
                uiCamera,
                out Vector2 origin))
        {
            return;
        }

        // Create all pieces this frame so they burst together.
        for (int i = 0; i < piecesPerBurst; i++)
        {
            Vector2 spawnOffset = Random.insideUnitCircle * emissionRadius;

            GameObject piece = new GameObject(
                "ConfettiPiece",
                typeof(RectTransform),
                typeof(Image)
            );

            piece.transform.SetParent(transform, false);

            RectTransform rect = piece.GetComponent<RectTransform>();
            rect.anchoredPosition = origin + spawnOffset;
            rect.sizeDelta = pieceSize;
            rect.localRotation = Quaternion.Euler(
                0f,
                0f,
                Random.Range(0f, 360f)
            );

            Image image = piece.GetComponent<Image>();
            image.sprite = confettiSprites[
                Random.Range(0, confettiSprites.Length)
            ];

            image.color = colors != null && colors.Length > 0
                ? colors[Random.Range(0, colors.Length)]
                : Color.white;

            image.raycastTarget = false;

            // Send pieces outward from the emitter's center.
            Vector2 direction = spawnOffset.sqrMagnitude > 0.001f
                ? spawnOffset.normalized
                : Random.insideUnitCircle.normalized;

            // Avoid a zero direction if the random vector is extremely small.
            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.up;

            // Keep the initial burst direction upward or sideways.
            if (direction.y < 0f)
                direction.y = -direction.y;

            Vector2 velocity =
                direction * Random.Range(spreadSpeed * 0.5f, spreadSpeed);

            StartCoroutine(AnimatePiece(rect, image, velocity));
        }
    }

    private IEnumerator AnimatePiece(
        RectTransform rect,
        Image image,
        Vector2 velocity)
    {
        float elapsed = 0f;

        while (elapsed < lifetime)
        {
            if (rect == null || image == null)
                yield break;

            float deltaTime = Time.unscaledDeltaTime;
            elapsed += deltaTime;

            velocity.y -= gravity * deltaTime;
            rect.anchoredPosition += velocity * deltaTime;
            rect.Rotate(0f, 0f, 500f * deltaTime);

            Color color = image.color;
            color.a = Mathf.Clamp01(1f - elapsed / lifetime);
            image.color = color;

            yield return null;
        }

        if (rect != null)
            Destroy(rect.gameObject);
    }
}