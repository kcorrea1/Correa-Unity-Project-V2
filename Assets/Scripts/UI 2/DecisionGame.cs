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

        [TextArea(2, 5)]
        public string wrongAnswerFeedback;
    }

    [TextArea]
    public string sharedQuestion;

    [Header("Cards and UI")]
    public Card[] cards;
    public Image cardImage;
    public Image cardBorder;
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public GameObject feedbackPanel;
    public Button continueButton;
    public Button finishButton;

    [Header("Card movement target")]
    public RectTransform cardToMove;
    public float upY = 700f;
    public float downY = -700f;
    [Min(1f)] public float moveSpeed = 800f;

    [Header("Card appearance")]
    [Min(0f)] public float popDuration = 0.25f;
    [Min(1f)] public float popStartScale = 1.08f;
    [Range(0.9f, 1f)] public float popDipScale = 0.98f;
    [Min(0f)] public float firstCardPopDelay = 0.5f;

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
    private bool waitingForContinue;
    private bool isPopping;
    private bool isShaking;
    private Vector2 cardStartPosition;
    private Vector3 cardStartScale;

    private bool HasPlayableCard =>
        cardToMove != null &&
        cards != null &&
        currentCardIndex < cards.Length;

    private void OnEnable()
    {
        currentCardIndex = 0;
        choiceMade = false;
        isPopping = false;
        isShaking = false;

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

        // Read these values before ShowCard hides the card.
        cardStartPosition = cardToMove.anchoredPosition;
        cardStartScale = cardToMove.localScale;

        if (finishButton != null)
            finishButton.gameObject.SetActive(false);

        SetFeedback("");
        SetWaitingForContinue(false);

        ShowCard(delayPop: true);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;

        if (keyboard == null || !HasPlayableCard)
            return;

        if (waitingForContinue)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame)
                ChooseUp();
            else if (keyboard.downArrowKey.wasPressedThisFrame)
                ChooseDown();

            return;
        }

        if (choiceMade || isPopping)
            return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
            ChooseUp();
        else if (keyboard.downArrowKey.wasPressedThisFrame)
            ChooseDown();
    }

    public void ChooseUp()
    {
        if (waitingForContinue)
        {
            ContinueAfterAnswer(true);
            return;
        }

        Choose(true);
    }

    public void ChooseDown()
    {
        if (waitingForContinue)
        {
            ContinueAfterAnswer(false);
            return;
        }

        Choose(false);
    }

    private void ContinueAfterAnswer(bool slideUp)
    {
        if (!HasPlayableCard || !choiceMade || !waitingForContinue)
            return;

        SetWaitingForContinue(false);
        StartCoroutine(SlideOutThenNext(slideUp));
    }

    private void ShakeCard()
    {
        if (!isShaking)
            StartCoroutine(ShakeCardCoroutine());
    }

    private IEnumerator ShakeCardCoroutine()
    {
        isShaking = true;

        float duration = 0.4f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float wobble = Mathf.Sin(elapsed * 40f) * wobbleAmount;
            cardToMove.anchoredPosition =
                cardStartPosition + new Vector2(wobble, 0f);

            yield return null;
        }

        cardToMove.anchoredPosition = cardStartPosition;
        isShaking = false;
    }

    private void SetWaitingForContinue(bool waiting)
    {
        waitingForContinue = waiting;

        if (continueButton != null)
            continueButton.interactable = waiting;
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null)
            feedbackText.text = message;

        if (feedbackPanel != null)
            feedbackPanel.SetActive(!string.IsNullOrEmpty(message));
    }

    private string GetWrongAnswerFeedback()
    {
        string message = cards[currentCardIndex].wrongAnswerFeedback;
        return string.IsNullOrWhiteSpace(message) ? "Wrong!" : message;
    }

    private void Choose(bool choseUp)
    {
        if (!HasPlayableCard || isPopping || choiceMade)
            return;

        choiceMade = true;

        bool correct = choseUp == cards[currentCardIndex].upIsCorrect;

        if (cardBorder != null)
            cardBorder.color = correct ? correctBorderColor : wrongBorderColor;

        if (correct)
        {
            SetFeedback("");
            StartCoroutine(ShowCorrectFeedbackThenMove(choseUp));
        }
        else
        {
            SetFeedback(GetWrongAnswerFeedback());
            StartCoroutine(StruggleThenWaitForContinue(choseUp));
        }
    }

    private IEnumerator ShowCorrectFeedbackThenMove(bool choseUp)
    {
        if (feedbackDelay > 0f)
            yield return new WaitForSeconds(feedbackDelay);

        yield return SlideOutThenNext(choseUp);
    }

    private IEnumerator StruggleThenWaitForContinue(bool choseUp)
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
        SetWaitingForContinue(true);

        SetFeedback(
            GetWrongAnswerFeedback() +
            "\n\nPress Up or Down to continue."
        );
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
        choiceMade = false;
        SetWaitingForContinue(false);
        SetFeedback("");

        if (currentCardIndex >= cards.Length)
        {
            if (questionText != null)
                questionText.text = "Great job!";

            if (cardImage != null)
                cardImage.gameObject.SetActive(false);

            if (cardBorder != null)
                cardBorder.gameObject.SetActive(false);

            if (finishButton != null)
            {
                finishButton.interactable = true;
                finishButton.gameObject.SetActive(true);
            }

            return;
        }

        ShowCard();
    }

    private void ShowCard(bool delayPop = false)
    {
        if (cardToMove == null || cards == null || currentCardIndex >= cards.Length)
            return;

        cardToMove.anchoredPosition = cardStartPosition;

        if (cardBorder != null)
        {
            cardBorder.gameObject.SetActive(true);
            cardBorder.color = neutralBorderColor;
        }

        if (questionText != null)
            questionText.text = sharedQuestion;

        if (cardImage != null)
        {
            cardImage.gameObject.SetActive(true);
            cardImage.sprite = cards[currentCardIndex].image;
        }

        if (delayPop && firstCardPopDelay > 0f)
        {
            // Keep the whole card hidden until its delay has elapsed.
            isPopping = true;
            cardToMove.gameObject.SetActive(false);
            StartCoroutine(ShowCardAfterDelay());
        }
        else
        {
            cardToMove.gameObject.SetActive(true);
            StartCoroutine(PlayCardPop());
        }
    }

    private IEnumerator ShowCardAfterDelay()
    {
        yield return new WaitForSecondsRealtime(firstCardPopDelay);

        if (cardToMove == null)
        {
            isPopping = false;
            yield break;
        }

        cardToMove.anchoredPosition = cardStartPosition;
        cardToMove.gameObject.SetActive(true);

        yield return PlayCardPop();
    }

    private IEnumerator PlayCardPop()
    {
        float duration = popDuration;

        if (duration <= 0f)
        {
            cardToMove.localScale = cardStartScale;
            isPopping = false;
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
                scale = Mathf.SmoothStep(
                    popDipScale,
                    1f,
                    (t - dipPoint) / (1f - dipPoint)
                );

            cardToMove.localScale = cardStartScale * scale;
        }

        cardToMove.localScale = cardStartScale;
        isPopping = false;
    }
}