using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridRecapGame : MonoBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public Button button;

        [Header("Tile artwork")]
        public Sprite tileSprite;

        public bool isCorrect;

        // Stored at runtime; found automatically from the Button.
        [System.NonSerialized] public Image image;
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

            if (cells[i].button != null)
            {
                // Find the Image on the Button or anywhere beneath it.
                cells[i].image = cells[i].button.GetComponentInChildren<Image>(true);

                if (cells[i].image == null)
                {
                    Debug.LogWarning(
                        $"No UI Image found on {cells[i].button.name} or its children.",
                        cells[i].button);
                }

                cells[i].button.onClick.AddListener(() => ToggleCell(index));
            }
            else
            {
                Debug.LogWarning($"No Button assigned for grid cell {i}.", this);
            }

            if (cells[i].image != null && cells[i].tileSprite != null)
            {
                cells[i].image.sprite = cells[i].tileSprite;
                cells[i].image.preserveAspect = true;
            }
        }
    }

    private void OnEnable()
    {
        ApplyQuestion();
        ResetGame();
    }

    public void ApplyQuestion()
    {
        if (promptText != null)
            promptText.text = question;
        else
            Debug.LogWarning("GridRecapGame: Assign a TMP text object to Prompt Text.", this);
    }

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

    private void OnDestroy()
    {
        if (cells == null)
            return;

        foreach (Cell cell in cells)
        {
            if (cell != null && cell.button != null)
                cell.button.onClick.RemoveAllListeners();
        }
    }
}