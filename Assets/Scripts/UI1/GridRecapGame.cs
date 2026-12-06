using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridRecapGame : MonoBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public Button button;
        public Image image;

        [Header("Tile artwork")]
        public Sprite tileSprite;

        public bool isCorrect;
    }

    [Header("Grid")]
    public Cell[] cells;

    [Header("UI")]
    public TMP_Text promptText;
    [TextArea(2, 5)]
    public string question;

    public TMP_Text feedbackText;

    [Header("Completion")]
    public PresentationController presentationController;

    [Header("Tile colors")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    private bool[] selected;
    private bool completed;

    private void Awake()
    {
        if (cells == null)
            cells = new Cell[0];

        selected = new bool[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            int index = i;

            if (cells[i] == null)
                continue;

            if (cells[i].image != null && cells[i].tileSprite != null)
                cells[i].image.sprite = cells[i].tileSprite;

            if (cells[i].button != null)
                cells[i].button.onClick.AddListener(() => ToggleCell(index));
        }
    }

    private void OnEnable()
    {
        ApplyQuestion();
        ResetGame();
    }

    /// <summary>
    /// Copies the Inspector question into the linked TMP text object.
    /// </summary>
    public void ApplyQuestion()
    {
        if (promptText != null)
            promptText.text = question;
        else
            Debug.LogWarning("GridRecapGame: Assign a TMP text object to Prompt Text.", this);
    }

    /// <summary>
    /// Optional: lets another script change the question at runtime.
    /// </summary>
    public void SetQuestion(string newQuestion)
    {
        question = newQuestion;
        ApplyQuestion();
    }

    private void ToggleCell(int index)
    {
        if (completed || index < 0 || index >= cells.Length)
            return;

        if (cells[index] == null)
            return;

        selected[index] = !selected[index];

        if (cells[index].image != null)
        {
            cells[index].image.color = !selected[index]
                ? normalColor
                : (cells[index].isCorrect ? correctColor : wrongColor);
        }

        if (feedbackText != null)
            feedbackText.text = "";

        if (AreAllCorrectTilesSelected())
            CompleteGame();
    }

    private bool AreAllCorrectTilesSelected()
    {
        bool hasCorrectTile = false;

        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == null || !cells[i].isCorrect)
                continue;

            hasCorrectTile = true;

            if (!selected[i])
                return false;
        }

        return hasCorrectTile;
    }

    private void CompleteGame()
    {
        if (completed)
            return;

        completed = true;

        if (feedbackText != null)
            feedbackText.text = "Correct! Select Continue to move on.";

        if (presentationController != null)
        {
            Debug.Log("Grid game complete; calling PresentationController.");
            presentationController.MiniGameFinished();
        }
        else
        {
            Debug.LogWarning("Assign the PresentationController.", this);
        }
    }

    private void ResetGame()
    {
        completed = false;

        if (cells == null)
            cells = new Cell[0];

        if (selected == null || selected.Length != cells.Length)
            selected = new bool[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            selected[i] = false;

            if (cells[i] != null && cells[i].image != null)
                cells[i].image.color = normalColor;
        }

        if (feedbackText != null)
            feedbackText.text = "";
    }
}