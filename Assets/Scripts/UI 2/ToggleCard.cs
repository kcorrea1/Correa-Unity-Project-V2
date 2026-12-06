using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Card faces")]
    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;

    [Header("Artwork sprites")]
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;

    [Header("Click")]
    [SerializeField] private Button cardButton;

    [Header("Hover effect")]
    [SerializeField] private RectTransform hoverTarget;
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float hoverHeight = 12f;
    [SerializeField] private float hoverSpeed = 12f;

    private bool isFlipped;
    private bool isHovered;
    private Vector3 originalScale;
    private Vector2 originalPosition;

    private void Awake()
    {
        ApplySprite(front, frontSprite);
        ApplySprite(back, backSprite);

        if (cardButton == null)
            cardButton = GetComponent<Button>();

        if (hoverTarget == null)
            hoverTarget = transform as RectTransform;

        if (hoverTarget != null)
        {
            originalScale = hoverTarget.localScale;
            originalPosition = hoverTarget.anchoredPosition;
        }

        ResetCard();

        if (cardButton != null)
            cardButton.onClick.AddListener(Flip);
        else
            Debug.LogWarning("Assign a Button component to Card Button.", this);
    }

    private void Update()
    {
        if (hoverTarget == null)
            return;

        Vector3 targetScale = isHovered
            ? originalScale * hoverScale
            : originalScale;

        Vector2 targetPosition = originalPosition +
            (isHovered ? Vector2.up * hoverHeight : Vector2.zero);

        hoverTarget.localScale = Vector3.Lerp(
            hoverTarget.localScale,
            targetScale,
            Time.unscaledDeltaTime * hoverSpeed);

        hoverTarget.anchoredPosition = Vector2.Lerp(
            hoverTarget.anchoredPosition,
            targetPosition,
            Time.unscaledDeltaTime * hoverSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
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

        if (image != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.rectTransform.localScale = Vector3.one;
        }
        else
        {
            Debug.LogWarning($"No UI Image found under {face.name}.", face);
        }
    }

    public void Flip()
    {
        if (front == null || back == null)
        {
            Debug.LogWarning("Assign both card faces in the Inspector.", this);
            return;
        }

        isFlipped = !isFlipped;
        front.SetActive(!isFlipped);
        back.SetActive(isFlipped);
    }

    public void ResetCard()
    {
        isFlipped = false;

        if (front != null) front.SetActive(true);
        if (back != null) back.SetActive(false);
    }
}