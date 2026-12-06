using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
public class SingleQuestionCardGame : MonoBehaviour
{
[System.Serializable]
public class Card
{
public string question;
public Sprite image;
public bool upIsCorrect;
}
public Card[] cards;
public Image cardImage;
public TMP_Text questionText;
public TMP_Text feedbackText;
public DependantImageMove cardMovement;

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

    cardMovement.MakeChoice(choseUp);
    Invoke(nameof(NextCard), 0.8f);
}

void NextCard()
{
    currentCardIndex++;

    if (currentCardIndex >= cards.Length)
    {
        questionText.text = "Thanks for playing!";
        feedbackText.text = "";
        cardImage.gameObject.SetActive(false);
        return;
    }

    cardMovement.ResetCard();
    choiceMade = false;
    feedbackText.text = "";
    ShowCard();
}

void ShowCard()
{
    Card card = cards[currentCardIndex];
    questionText.text = card.question;
    cardImage.sprite = card.image;
}
}