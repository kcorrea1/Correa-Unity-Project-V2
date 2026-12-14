using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardCarousel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Card Prefab")]
    [SerializeField] private RectTransform cardPrefab;
    [SerializeField, Min(0)] private int cardCount = 5;
    [SerializeField] private RectTransform cardSpawnParent;

    [Header("Carousel Layout")]
    [SerializeField] private float sideOffsetX = 150f;
    [SerializeField] private float sideOffsetY = 0f;
    [SerializeField, Min(0f)] private float scaleStep = 0.05f;
    [SerializeField, Range(0.1f, 1f)] private float minimumScale = 0.75f;
    [SerializeField] private float animationSpeed = 10f;

    [Header("Controls")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private float swipeThreshold = 60f;

    private readonly List<RectTransform> cards = new();

    private int selectedIndex;
    private float pointerDownX;
    private bool pointerIsDown;

    private void Awake()
    {
        CreateCards();

        if (previousButton != null)
            previousButton.onClick.AddListener(ShowPrevious);

        if (nextButton != null)
            nextButton.onClick.AddListener(ShowNext);

        ShowCard(0);
    }

    private void CreateCards()
    {
        cards.Clear();

        if (cardPrefab == null)
        {
            Debug.LogWarning("CardCarousel: Assign a Card Prefab in the Inspector.", this);
            return;
        }

        // Use the assigned parent, or fall back to this object.
        Transform parent = cardSpawnParent != null
            ? cardSpawnParent
            : transform;

        for (int i = 0; i < cardCount; i++)
        {
            RectTransform card = Instantiate(cardPrefab, parent, false);
            card.name = $"{cardPrefab.name} {i + 1}";

            card.localPosition = Vector3.zero;
            card.localRotation = Quaternion.identity;
            card.localScale = Vector3.one;

            // Center anchors and pivot for predictable positioning.
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);

            cards.Add(card);
        }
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
            RectTransform card = cards[i];

            if (card == null)
                continue;

            // No wrapping: prior cards remain left, upcoming cards remain right.
            int offset = i - selectedIndex;
            int depth = Mathf.Abs(offset);

            Vector2 targetPosition = new Vector2(
                offset * sideOffsetX,
                -depth * sideOffsetY
            );

            float targetScale = Mathf.Max(
                minimumScale,
                1f - depth * scaleStep
            );

            card.anchoredPosition = Vector2.Lerp(
                card.anchoredPosition,
                targetPosition,
                Time.deltaTime * animationSpeed
            );

            card.localScale = Vector3.Lerp(
                card.localScale,
                Vector3.one * targetScale,
                Time.deltaTime * animationSpeed
            );
        }
    }

    private void ShowCard(int index)
    {
        if (cards.Count == 0)
            return;

        // Stop at either end instead of wrapping around.
        selectedIndex = Mathf.Clamp(index, 0, cards.Count - 1);

        // Draw cards farther from the selected card first.
        List<RectTransform> orderedCards = new(cards);
        orderedCards.Sort((a, b) =>
        {
            int aIndex = cards.IndexOf(a);
            int bIndex = cards.IndexOf(b);

            int aDistance = Mathf.Abs(aIndex - selectedIndex);
            int bDistance = Mathf.Abs(bIndex - selectedIndex);

            return bDistance.CompareTo(aDistance);
        });

        for (int i = 0; i < orderedCards.Count; i++)
        {
            if (orderedCards[i] != null)
                orderedCards[i].SetSiblingIndex(i);
        }

        UpdateButtonStates();
    }

    public void ShowNext()
    {
        if (selectedIndex < cards.Count - 1)
            ShowCard(selectedIndex + 1);
    }

    public void ShowPrevious()
    {
        if (selectedIndex > 0)
            ShowCard(selectedIndex - 1);
    }

    public void SelectCard(int index)
    {
        if (index < 0 || index >= cards.Count)
            return;

        ShowCard(index);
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