using TMPro;
using UnityEngine;

public class ActivityPanelController : MonoBehaviour
{
    [System.Serializable]
    public class SequenceStep
    {
        public GameObject panel;
        public TMP_Text textToChange;
        [TextArea] public string text;
    }

    [Header("Sequence — add one entry for each step")]
    [SerializeField] private SequenceStep[] sequence;

    private int currentStep = 0;

    private void Start()
    {
        if (sequence == null || sequence.Length == 0)
        {
            Debug.LogError("Sequence is empty.", this);
            return;
        }

        ShowStep(currentStep);
    }

    public void NextPanel()
    {
        if (sequence == null || sequence.Length == 0)
            return;

        currentStep = (currentStep + 1) % sequence.Length;
        ShowStep(currentStep);
    }

    public void PreviousPanel()
    {
        if (sequence == null || sequence.Length == 0)
            return;

        currentStep = (currentStep - 1 + sequence.Length) % sequence.Length;
        ShowStep(currentStep);
    }

    private void ShowStep(int stepIndex)
    {
        // Hide every panel used in the sequence.
        foreach (SequenceStep item in sequence)
        {
            if (item != null && item.panel != null)
                item.panel.SetActive(false);
        }

        SequenceStep current = sequence[stepIndex];

        if (current == null || current.panel == null)
        {
            Debug.LogError($"Sequence step {stepIndex} has no panel assigned.", this);
            return;
        }

        if (current.textToChange != null)
            current.textToChange.text = current.text;

        current.panel.SetActive(true);
    }
}