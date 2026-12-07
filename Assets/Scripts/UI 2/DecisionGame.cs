using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DecisionGame : MonoBehaviour
{
    [System.Serializable]
    public class Card
    {
        public Sprite image;
        public bool upIsCorrect;
    }

    [TextArea]
    public string sharedQuestion;

    [Header("Cards and UI")]
    public Card[] cards;
    public Image cardImage;
    public Image cardBorder;
    public TMP_Text questionText;
    public TMP_Text feedbackText;

    [Header("Card movement target")]
    public RectTransform cardToMove;
    public float upY = 700f;
    public float downY = -700f;
    [Min(1f)] public float moveSpeed = 800f;

    [Header("Card appearance")]
    [Min(0f)] public float popDuration = 0.25f;
    [Min(1f)] public float popStartScale = 1.08f;
    [Range(0.9f, 1f)] public float popDipScale = 0.98f;

    [Header("Timing")]
    [Min(0f)] public float feedbackDelay = 1.5f;
    [Min(0f)] public float slideDelay = 0.8f;

    [Header("Wrong-answer struggle")]
    public float struggleDistance = 80f;
    public float struggleSpeed = 3f;
    public float wobbleAmount = 8f;

    [Header("Border colors")]
    public Color neutralBorderColor = Color.white;
    public Color correctBorderColor = Color.green;
    public Color wrongBorderColor = Color.red;

    private int currentCardIndex;
    private bool choiceMade;
    private bool waitingForEnter;
    private bool lastChoiceWasUp;
    private bool isPopping;
    private Vector2 cardStartPosition;
    private Vector3 cardStartScale;

    private void Start()
    {
        if (cards == null || cards.Length == 0)
        {
            Debug.LogWarning("DecisionGame has no cards assigned.", this);
            return;
        }

        if (cardToMove == null)
        {
            Debug.LogWarning("Assign the card's RectTransform to Card To Move.", this);
            return;
        }

        cardStartPosition = cardToMove.anchoredPosition;
        cardStartScale = cardToMove.localScale;
        ShowCard();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null || cardToMove == null ||
            cards == null || currentCardIndex >= cards.Length)
            return;

        if (waitingForEnter)
        {
            if (keyboard.enterKey.wasPressedThisFrame ||
                keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                waitingForEnter = false;
                StartCoroutine(SlideOutThenNext(lastChoiceWasUp));
            }

            return;
        }

        if (choiceMade || isPopping)
            return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
            ChooseUp();
        else if (keyboard.downArrowKey.wasPressedThisFrame)
            ChooseDown();
    }

    // Optional UI Button On Click() methods.
    public void ChooseUp() => Choose(true);
    public void ChooseDown() => Choose(false);

    private void Choose(bool choseUp)
    {
        if (isPopping || choiceMade || cardToMove == null ||
            cards == null || currentCardIndex >= cards.Length)
            return;

        choiceMade = true;
        lastChoiceWasUp = choseUp;

        bool correct = choseUp == cards[currentCardIndex].upIsCorrect;

        if (cardBorder != null)
            cardBorder.color = correct ? correctBorderColor : wrongBorderColor;

        if (feedbackText != null)
            feedbackText.text = correct ? "Correct!" : "Wrong!";

        if (correct)
            StartCoroutine(ShowCorrectFeedbackThenMove(choseUp));
        else
            StartCoroutine(StruggleThenWaitForEnter(choseUp));
    }

    private IEnumerator ShowCorrectFeedbackThenMove(bool choseUp)
    {
        if (feedbackDelay > 0f)
            yield return new WaitForSeconds(feedbackDelay);

        yield return SlideOutThenNext(choseUp);
    }

    private IEnumerator StruggleThenWaitForEnter(bool choseUp)
    {
        float direction = choseUp ? 1f : -1f;
        float elapsed = 0f;

        while (elapsed < feedbackDelay)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.PingPong(elapsed * struggleSpeed, 1f);
            float wobble = Mathf.Sin(elapsed * struggleSpeed * 8f) * wobbleAmount;

            cardToMove.anchoredPosition = cardStartPosition + new Vector2(
                wobble,
                direction * struggleDistance * progress
            );

            yield return null;
        }

        cardToMove.anchoredPosition = cardStartPosition;
        waitingForEnter = true;

        if (feedbackText != null)
            feedbackText.text = "Wrong! Press Enter to continue.";
    }

    private IEnumerator SlideOutThenNext(bool choseUp)
    {
        Vector2 destination = new Vector2(
            cardStartPosition.x,
            choseUp ? upY : downY
        );

        float speed = Mathf.Max(1f, moveSpeed);

        while (cardToMove.anchoredPosition != destination)
        {
            cardToMove.anchoredPosition = Vector2.MoveTowards(
                cardToMove.anchoredPosition,
                destination,
                speed * Time.deltaTime
            );

            yield return null;
        }

        cardToMove.anchoredPosition = destination;

        if (slideDelay > 0f)
            yield return new WaitForSeconds(slideDelay);

        NextCard();
    }

    private void NextCard()
    {
        currentCardIndex++;

        if (feedbackText != null)
            feedbackText.text = "";

        if (currentCardIndex >= cards.Length)
        {
            if (questionText != null)
                questionText.text = "Great job!";

            if (cardImage != null)
                cardImage.gameObject.SetActive(false);

            if (cardBorder != null)
                cardBorder.gameObject.SetActive(false);

            return;
        }

        choiceMade = false;
        waitingForEnter = false;
        ShowCard();
    }

    private void ShowCard()
    {
        cardToMove.anchoredPosition = cardStartPosition;

        if (cardBorder != null)
            cardBorder.color = neutralBorderColor;

        if (questionText != null)
            questionText.text = sharedQuestion;

        if (cardImage != null)
            cardImage.sprite = cards[currentCardIndex].image;

        StartCoroutine(PlayCardPop());
    }

    private IEnumerator PlayCardPop()
    {
        float duration = popDuration;

        if (duration <= 0f)
        {
            cardToMove.localScale = cardStartScale;
            yield break;
        }

        isPopping = true;
        cardToMove.localScale = cardStartScale * popStartScale;

        float elapsed = 0f;
        const float dipPoint = 0.65f;

        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float scale;

            if (popDipScale >= 1f)
                scale = Mathf.SmoothStep(popStartScale, 1f, t);
            else if (t < dipPoint)
                scale = Mathf.SmoothStep(popStartScale, popDipScale, t / dipPoint);
            else
                scale = Mathf.SmoothStep(popDipScale, 1f, (t - dipPoint) / (1f - dipPoint));

            cardToMove.localScale = cardStartScale * scale;
        }

        cardToMove.localScale = cardStartScale;
        isPopping = false;
    }
}