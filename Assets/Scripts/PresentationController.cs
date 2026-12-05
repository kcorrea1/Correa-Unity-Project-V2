using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PresentationController : MonoBehaviour
{
    [System.Serializable]
    public class Slide
    {
        public Sprite image;

        [TextArea(2, 5)]
        public string text;

        [Header("Optional mini-game after this slide")]
        public bool launchMiniGameAfter;
        public GameObject miniGamePanel;
    }

    [Header("Slides")]
    public Slide[] slides;

    [Header("Shared UI")]
    public Image cardImage;
    public TMP_Text questionText;
    public Button nextButton;
    public TMP_Text nextButtonText; // Optional
    public TMP_Text miniGameCompletionText; // Optional

    [Header("Flow")]
    public InteractionFlow interactionFlow;

    private int currentSlideIndex;
    private bool waitingForMiniGame;
    private bool miniGameCompletedForCurrentSlide;

    private void OnEnable()
    {
        currentSlideIndex = 0;
        waitingForMiniGame = false;
        miniGameCompletedForCurrentSlide = false;

        if (miniGameCompletionText != null)
            miniGameCompletionText.gameObject.SetActive(false);

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(AdvanceSlide);
            nextButton.onClick.AddListener(AdvanceSlide);
        }

        ShowSlide();
    }

    private void OnDisable()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(AdvanceSlide);
    }

    private void ShowSlide()
    {
        if (slides == null || slides.Length == 0)
        {
            Debug.LogWarning("PresentationController has no slides assigned.");
            return;
        }

        if (currentSlideIndex < 0 || currentSlideIndex >= slides.Length)
            return;

        Slide slide = slides[currentSlideIndex];

        if (cardImage != null)
        {
            cardImage.sprite = slide.image;
            cardImage.enabled = slide.image != null;
        }

        if (questionText != null)
            questionText.text = slide.text;

        if (nextButton != null)
            nextButton.interactable = true;

        if (nextButtonText != null)
        {
            if (slide.launchMiniGameAfter)
                nextButtonText.text = "Play Mini Game";
            else if (currentSlideIndex == slides.Length - 1)
                nextButtonText.text = "Start Quiz";
            else
                nextButtonText.text = "Continue";
        }
    }

    private void AdvanceSlide()
    {
        if (waitingForMiniGame || slides == null ||
            currentSlideIndex < 0 || currentSlideIndex >= slides.Length)
            return;

        // The mini-game is complete. This click hides its panel and advances.
        if (miniGameCompletedForCurrentSlide)
        {
            Slide completedSlide = slides[currentSlideIndex];

            if (completedSlide.miniGamePanel != null)
                completedSlide.miniGamePanel.SetActive(false);

            miniGameCompletedForCurrentSlide = false;

            if (miniGameCompletionText != null)
                miniGameCompletionText.gameObject.SetActive(false);

            GoToNextSlide();
            return;
        }

        Slide slide = slides[currentSlideIndex];

        if (slide.launchMiniGameAfter)
        {
            if (slide.miniGamePanel == null)
            {
                Debug.LogWarning(
                    $"Slide {currentSlideIndex + 1} is set to launch a mini-game, " +
                    "but no Mini Game Panel is assigned."
                );
                return;
            }

            waitingForMiniGame = true;
            miniGameCompletedForCurrentSlide = false;

            if (nextButton != null)
                nextButton.interactable = false;

            slide.miniGamePanel.SetActive(true);
            return;
        }

        GoToNextSlide();
    }

    /// <summary>
    /// Called by the mini-game when the player completes it.
    /// Shows completion feedback and waits for the player to click Continue.
    /// </summary>
    public void MiniGameFinished()
    {
        Debug.Log($"MiniGameFinished called. waitingForMiniGame = {waitingForMiniGame}");

        if (!waitingForMiniGame)
            return;

        // Keep the mini-game panel visible until the player clicks Continue.
        waitingForMiniGame = false;
        miniGameCompletedForCurrentSlide = true;

        if (miniGameCompletionText != null)
        {
            miniGameCompletionText.text = "Correct! Select Continue to move on.";
            miniGameCompletionText.gameObject.SetActive(true);
        }

        if (nextButton != null)
            nextButton.interactable = true;

        if (nextButtonText != null)
            nextButtonText.text = "Continue";
    }

    private void GoToNextSlide()
    {
        currentSlideIndex++;

        if (currentSlideIndex < slides.Length)
        {
            ShowSlide();
        }
        else if (interactionFlow != null)
        {
            interactionFlow.StartQuiz();
        }
        else
        {
            Debug.LogWarning("Assign the InteractionFlow in the Inspector.");
        }
    }
}