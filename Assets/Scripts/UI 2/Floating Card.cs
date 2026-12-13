using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float lift = 18f;
    [SerializeField] private float scaleUp = 1.04f;
    [SerializeField] private float speed = 12f;

    private RectTransform rectTransform;
    private Vector2 restingPosition;
    private Vector3 restingScale;
    private bool hovered;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        restingPosition = rectTransform.anchoredPosition;
        restingScale = rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) => hovered = false;

    private void Update()
    {
        Vector2 targetPosition = restingPosition + (hovered ? Vector2.up * lift : Vector2.zero);
        Vector3 targetScale = hovered ? restingScale * scaleUp : restingScale;

        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition, targetPosition, Time.deltaTime * speed);

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale, targetScale, Time.deltaTime * speed);
    }
}