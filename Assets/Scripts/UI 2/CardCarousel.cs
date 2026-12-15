using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardCarousel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [System.Serializable]
    public class CardDefinition
    {
        [TextArea]
        public string cardTitle;

        [TextArea]
        public string cardDescription;

        public Sprite cardImage;
        public bool hasButton;
        public GameObject targetPanel;
    }

    [Header("Card Prefab")]
    [SerializeField] private RectTransform cardPrefab;
    [SerializeField, Min(0)] private int cardCount = 5;
    [SerializeField] private RectTransform cardSpawnParent;

    [Header("Card Content — one entry per card")]
    [SerializeField] private TMP_Text cardTitleTemplate;
    [SerializeField] private TMP_Text cardDescriptionTemplate;
    [SerializeField] private Image cardImageTemplate;

    [Header("Optional Card Button")]
    [SerializeField] private Button cardButtonTemplate;
    [SerializeField] private List<CardDefinition> cardDefinitions = new();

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

            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);

            SetCardContent(card, i);
            ConfigureCardButton(card, i);
            cards.Add(card);
        }
    }

    private void SetCardContent(RectTransform card, int index)
    {
        if (!TryGetDefinition(index, out CardDefinition definition))
            return;

        TMP_Text titleText = FindTextInCard(card, cardTitleTemplate);
        if (titleText != null)
            titleText.text = definition.cardTitle;

        TMP_Text descriptionText = FindTextInCard(card, cardDescriptionTemplate);
        if (descriptionText != null)
            descriptionText.text = definition.cardDescription;

        Image cardImage = FindImageInCard(card, cardImageTemplate);
        if (cardImage != null)
        {
            cardImage.sprite = definition.cardImage;
            cardImage.enabled = definition.cardImage != null;
        }
    }

    private void ConfigureCardButton(RectTransform card, int index)
    {
        Button cardButton = FindCardButton(card);

        if (cardButton == null)
            return;

        // Start hidden; visibility is updated when the selected card changes.
        cardButton.gameObject.SetActive(false);
        cardButton.onClick.RemoveAllListeners();

        if (!TryGetDefinition(index, out CardDefinition definition) ||
            !definition.hasButton)
            return;

        if (definition.targetPanel != null)
        {
            GameObject targetPanel = definition.targetPanel;
            cardButton.onClick.AddListener(() => targetPanel.SetActive(true));
        }
    }

    private bool TryGetDefinition(int index, out CardDefinition definition)
    {
        definition = null;

        if (cardDefinitions == null ||
            index < 0 ||
            index >= cardDefinitions.Count ||
            cardDefinitions[index] == null)
        {
            return false;
        }

        definition = cardDefinitions[index];
        return true;
    }

    private void UpdateCardButtonVisibility()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null)
                continue;

            bool shouldShow =
                i == selectedIndex &&
                TryGetDefinition(i, out CardDefinition definition) &&
                definition.hasButton;

            Button cardButton = FindCardButton(cards[i]);

            if (cardButton != null)
                cardButton.gameObject.SetActive(shouldShow);
        }
    }

    private Button FindCardButton(RectTransform card)
    {
        if (cardButtonTemplate == null)
            return null;

        Button[] buttons = card.GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
        {
            if (button.name == cardButtonTemplate.name)
                return button;
        }

        Debug.LogWarning(
            $"CardCarousel: Could not find a Button named '{cardButtonTemplate.name}' on '{card.name}'.",
            card);

        return null;
    }

    private TMP_Text FindTextInCard(RectTransform card, TMP_Text template)
    {
        if (template == null)
            return null;

        TMP_Text[] textComponents = card.GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text textComponent in textComponents)
        {
            if (textComponent.name == template.name)
                return textComponent;
        }

        Debug.LogWarning(
            $"CardCarousel: Could not find TMP text named '{template.name}' on card '{card.name}'.",
            card);

        return null;
    }

    private Image FindImageInCard(RectTransform card, Image template)
    {
        if (template == null)
            return null;

        Image[] imageComponents = card.GetComponentsInChildren<Image>(true);

        foreach (Image image in imageComponents)
        {
            if (image.name == template.name)
                return image;
        }

        Debug.LogWarning(
            $"CardCarousel: Could not find an Image named '{template.name}' on card '{card.name}'.",
            card);

        return null;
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

        selectedIndex = Mathf.Clamp(index, 0, cards.Count - 1);

        List<RectTransform> orderedCards = new(cards);
        orderedCards.Sort((a, b) =>
        {
            int aDistance = Mathf.Abs(cards.IndexOf(a) - selectedIndex);
            int bDistance = Mathf.Abs(cards.IndexOf(b) - selectedIndex);
            return bDistance.CompareTo(aDistance);
        });

        for (int i = 0; i < orderedCards.Count; i++)
        {
            if (orderedCards[i] != null)
                orderedCards[i].SetSiblingIndex(i);
        }

        UpdateButtonStates();
        UpdateCardButtonVisibility();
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
        if (index >= 0 && index < cards.Count)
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