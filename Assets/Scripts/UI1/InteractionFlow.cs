using UnityEngine;

public class InteractionFlow : MonoBehaviour
{
    public Behaviour presentationController;
    public CardDecisionGame quizController;

    private void Awake()
    {
        if (quizController != null)
            quizController.enabled = false;

        if (presentationController != null)
            presentationController.enabled = false;
    }

    private void Start()
    {
        StartPresentation();
    }

    public void StartPresentation()
    {
        if (quizController != null)
            quizController.enabled = false;

        if (presentationController != null)
            presentationController.enabled = true;
    }

    public void StartQuiz()
    {
        if (presentationController != null)
            presentationController.enabled = false;

        if (quizController != null)
            quizController.enabled = true;
    }
}