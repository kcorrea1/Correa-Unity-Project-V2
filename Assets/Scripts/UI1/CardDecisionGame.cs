using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class CardDecisionGame : MonoBehaviour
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
    public DependantImageMove cardMovement;

    public float feedbackDelay = 1.5f;
    public float slideDelay = 0.8f;

    public Color neutralBorderColor = Color.white;
    public Color correctBorderColor = Color.green;
    public Color wrongBorderColor = Color.red;

    private int currentCardIndex;
    private bool choiceMade;

    void Start()
    {
        ShowCard();
    }

    void Update()
    {
        if (choiceMade || currentCardIndex >= cards.Length) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            Choose(true);
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            Choose(false);
    }

    void Choose(bool choseUp)
    {
        choiceMade = true;

        bool correct = choseUp == cards[currentCardIndex].upIsCorrect;
        feedbackText.text = correct ? "Correct!" : "Wrong!";

        if (cardBorder != null)
            cardBorder.color = correct ? correctBorderColor : wrongBorderColor;

        StartCoroutine(ShowFeedbackThenMove(choseUp));
    }

    IEnumerator ShowFeedbackThenMove(bool choseUp)
    {
        // Keep the card still so the player can see the answer feedback.
        yield return new WaitForSeconds(feedbackDelay);

        cardMovement.MakeChoice(choseUp);

        // Wait while the card slides away.
        yield return new WaitForSeconds(slideDelay);

        NextCard();
    }

    void NextCard()
    {
        currentCardIndex++;

        if (currentCardIndex >= cards.Length)
        {
            questionText.text = "Great job!";
            feedbackText.text = "";
            cardImage.gameObject.SetActive(false);

            if (cardBorder != null)
                cardBorder.gameObject.SetActive(false);

            return;
        }

        cardMovement.ResetCard();
        choiceMade = false;
        feedbackText.text = "";

        if (cardBorder != null)
            cardBorder.color = neutralBorderColor;

        ShowCard();
    }

    void ShowCard()
    {
        Card card = cards[currentCardIndex];
        questionText.text = sharedQuestion;
        cardImage.sprite = card.image;
    }
}