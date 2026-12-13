using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardCarousel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Cards")]
    [SerializeField] private List<RectTransform> cards = new();

    [Header("Layout")]
    [SerializeField] private float spacing = 220f;
    [SerializeField] private float sideScale = 0.85f;
    [SerializeField] private float animationSpeed = 10f;

    [Header("Controls")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private float swipeThreshold = 60f;

    private int selectedIndex;
    private float pointerDownX;
    private bool pointerIsDown;

    private void Awake()
    {
        if (previousButton != null)
            previousButton.onClick.AddListener(ShowPrevious);

        if (nextButton != null)
            nextButton.onClick.AddListener(ShowNext);

        UpdateButtonStates();
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
                ShowPrevious();

            if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
                ShowNext();
        }

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null)
                continue;

            float offset = i - selectedIndex;
            Vector2 targetPosition = new Vector2(offset * spacing, 0f);
            Vector3 targetScale = Vector3.one *
                (i == selectedIndex ? 1f : sideScale);

            cards[i].anchoredPosition = Vector2.Lerp(
                cards[i].anchoredPosition,
                targetPosition,
                Time.deltaTime * animationSpeed);

            cards[i].localScale = Vector3.Lerp(
                cards[i].localScale,
                targetScale,
                Time.deltaTime * animationSpeed);
        }
    }

    public void ShowNext()
    {
        if (selectedIndex >= cards.Count - 1)
            return;

        selectedIndex++;
        UpdateButtonStates();
    }

    public void ShowPrevious()
    {
        if (selectedIndex <= 0)
            return;

        selectedIndex--;
        UpdateButtonStates();
    }

    public void SelectCard(int index)
    {
        if (index < 0 || index >= cards.Count)
            return;

        selectedIndex = index;
        UpdateButtonStates();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pointerDownX = eventData.position.x;
        pointerIsDown = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!pointerIsDown)
            return;

        pointerIsDown = false;

        float swipeDistance = eventData.position.x - pointerDownX;

        if (swipeDistance > swipeThreshold)
            ShowPrevious();
        else if (swipeDistance < -swipeThreshold)
            ShowNext();
    }

    private void UpdateButtonStates()
    {
        if (previousButton != null)
            previousButton.interactable = selectedIndex > 0;

        if (nextButton != null)
            nextButton.interactable = selectedIndex < cards.Count - 1;
    }

    private void OnDestroy()
    {
        if (previousButton != null)
            previousButton.onClick.RemoveListener(ShowPrevious);

        if (nextButton != null)
            nextButton.onClick.RemoveListener(ShowNext);
    }
}