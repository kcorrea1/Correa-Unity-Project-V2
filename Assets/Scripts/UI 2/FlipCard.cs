using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlipCard : MonoBehaviour
{
    [Header("Card faces")]
    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;
    [SerializeField] private Transform rotatingCard;

    [Header("Artwork sprites")]
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;

    [Header("Animation")]
    [SerializeField] private float flipDuration = 0.5f;

    private Button cardButton;
    private bool isFlipped;
    private bool isAnimating;

    private void Awake()
    {
        cardButton = GetComponent<Button>();

        ApplySprite(front, frontSprite);
        ApplySprite(back, backSprite);

        if (rotatingCard == null)
            Debug.LogError("Assign the Rotating Card child in the Inspector.", this);

        if (cardButton != null)
            cardButton.onClick.AddListener(Flip);
        else
            Debug.LogError("Put a Button component on the unrotated Card 1 object.", this);

        ResetCard();
    }

    private void OnDestroy()
    {
        if (cardButton != null)
            cardButton.onClick.RemoveListener(Flip);
    }

    private void ApplySprite(GameObject face, Sprite sprite)
    {
        if (face == null || sprite == null)
            return;

        Image image = face.GetComponentInChildren<Image>(true);
        if (image == null)
        {
            Debug.LogWarning($"No UI Image found under {face.name}.", face);
            return;
        }

        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = false; // Fill the Image's RectTransform area.
        image.rectTransform.localScale = Vector3.one;
    }

    public void Flip()
    {
        if (isAnimating || front == null || back == null || rotatingCard == null)
            return;

        StartCoroutine(FlipAnimation());
    }

    private IEnumerator FlipAnimation()
    {
        isAnimating = true;

        bool goingToBack = !isFlipped;
        float startAngle = isFlipped ? 180f : 0f;
        float endAngle = goingToBack ? 180f : 0f;
        float elapsed = 0f;

        while (elapsed < flipDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / flipDuration);

            rotatingCard.localRotation =
                Quaternion.Euler(0f, Mathf.Lerp(startAngle, endAngle, t), 0f);

            if (t >= 0.5f)
            {
                front.SetActive(!goingToBack);
                back.SetActive(goingToBack);
            }

            yield return null;
        }

        rotatingCard.localRotation = Quaternion.Euler(0f, endAngle, 0f);
        front.SetActive(!goingToBack);
        back.SetActive(goingToBack);

        isFlipped = goingToBack;
        isAnimating = false;
    }

    public void ResetCard()
    {
        StopAllCoroutines();
        isFlipped = false;
        isAnimating = false;

        if (rotatingCard != null)
            rotatingCard.localRotation = Quaternion.identity;

        if (front != null) front.SetActive(true);
        if (back != null) back.SetActive(false);
    }
}