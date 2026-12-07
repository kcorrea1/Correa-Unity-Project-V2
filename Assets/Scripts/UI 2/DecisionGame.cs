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

    public Card[] cards;
    public Image cardImage;
    public Image cardBorder;
    public TMP_Text questionText;
    public TMP_Text feedbackText;
    public GrossCardMovement cardMovement;

    public float feedbackDelay = 1.5f;
    public float slideDelay = 0.8f;

    public Color neutralBorderColor = Color.white;
    public Color correctBorderColor = Color.green;
    public Color wrongBorderColor = Color.red;

    private int currentCardIndex;
    private bool choiceMade;

    private void Start()
    {
        if (cards == null || cards.Length == 0)
        {
            Debug.LogWarning("DecisionGame has no cards assigned.", this);
            return;
        }

        ShowCard();
    }

    private void Update()
    {
        if (choiceMade || cards == null || currentCardIndex >= cards.Length)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            Choose(true);
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            Choose(false);
    }

    // These can also be connected to UI Button On Click() events.
    public void ChooseUp()
    {
        Choose(true);
    }

    public void ChooseDown()
    {
        Choose(false);
    }

    private void Choose(bool choseUp)
    {
        if (choiceMade || cards == null || currentCardIndex >= cards.Length)
            return;

        choiceMade = true;

        bool correct = choseUp == cards[currentCardIndex].upIsCorrect;

        if (feedbackText != null)
            feedbackText.text = correct ? "Correct!" : "Wrong!";

        if (cardBorder != null)
            cardBorder.color = correct ? correctBorderColor : wrongBorderColor;

        StartCoroutine(ShowFeedbackThenMove(choseUp));
    }

    private IEnumerator ShowFeedbackThenMove(bool choseUp)
    {
        // Keep the card still so the player can see the answer feedback.
        yield return new WaitForSeconds(feedbackDelay);

        if (cardMovement != null)
            cardMovement.MakeChoice(choseUp);
        else
            Debug.LogWarning("Assign Card Movement in the Inspector.", this);

        // Wait while the card slides away.
        yield return new WaitForSeconds(slideDelay);

        NextCard();
    }

    private void NextCard()
    {
        currentCardIndex++;

        if (currentCardIndex >= cards.Length)
        {
            if (questionText != null)
                questionText.text = "Great job!";

            if (feedbackText != null)
                feedbackText.text = "";

            if (cardImage != null)
                cardImage.gameObject.SetActive(false);

            if (cardBorder != null)
                cardBorder.gameObject.SetActive(false);

            return;
        }

        if (cardMovement != null)
            cardMovement.ResetCard();

        choiceMade = false;

        if (feedbackText != null)
            feedbackText.text = "";

        if (cardBorder != null)
            cardBorder.color = neutralBorderColor;

        ShowCard();
    }

    private void ShowCard()
    {
        if (cards == null || currentCardIndex >= cards.Length)
            return;

        Card card = cards[currentCardIndex];

        if (questionText != null)
            questionText.text = sharedQuestion;

        if (cardImage != null)
            cardImage.sprite = card.image;
    }
}