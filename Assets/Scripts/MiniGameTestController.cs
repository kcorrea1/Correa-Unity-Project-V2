using UnityEngine;

public class MiniGameTestController : MonoBehaviour
{
    public PresentationController presentationController;

    public void FinishMiniGame()
    {
        if (presentationController != null)
        {
            presentationController.MiniGameFinished();
        }
        else
        {
            Debug.LogWarning("Assign the PresentationController in the Inspector.");
        }
    }
}