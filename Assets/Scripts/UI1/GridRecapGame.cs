using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class GridRecapGame : MonoBehaviour
{
    [System.Serializable]
    public class Cell
    {
        public Button button;

        [Header("Tile artwork")]
        public Image artworkImage;
        public Sprite tileSprite;

        public bool isCorrect;

        [System.NonSerialized] public UnityAction clickListener;
        [System.NonSerialized] public Vector3 originalScale;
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

    [Header("Button colors")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Selection size")]
    [Range(0.75f, 1f)] public float selectedScale = 0.93f;

    private bool[] selected;
    private bool completed;

    private void Awake()
    {
        if (cells == null)
            cells = new Cell[0];

        selected = new bool[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            Cell cell = cells[i];
            if (cell == null)
                continue;

            if (cell.button != null)
            {
                cell.originalScale = cell.button.transform.localScale;

                int index = i;
                cell.clickListener = () => ToggleCell(index);
                cell.button.onClick.AddListener(cell.clickListener);

                if (cell.button.targetGraphic == null)
                    Debug.LogWarning($"Grid cell {i}: assign the Button's Target Graphic.", cell.button);
            }
            else
            {
                Debug.LogWarning($"Grid cell {i}: assign a Button.", this);
            }

            SetTileArtwork(cell, i);
        }
    }

    private void SetTileArtwork(Cell cell, int index)
    {
        Image artwork = cell.artworkImage;

        if (artwork == null)
        {
            Debug.LogWarning(
                $"Grid cell {index}: assign the child Artwork Image under the mask.",
                this
            );
            return;
        }

        artwork.sprite = cell.tileSprite;
        artwork.preserveAspect = true;

        if (cell.tileSprite == null)
            return;

        AspectRatioFitter fitter = artwork.GetComponent<AspectRatioFitter>();

        if (fitter == null)
        {
            Debug.LogWarning(
                $"Grid cell {index}: add an Aspect Ratio Fitter to the Artwork Slot.",
                artwork
            );
            return;
        }

        Rect spriteRect = cell.tileSprite.rect;
        fitter.aspectRatio = spriteRect.width / spriteRect.height;
        fitter.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight;
        artwork.preserveAspect = false;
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
            Debug.LogWarning("GridRecapGame: Assign Prompt Text.", this);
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
        UpdateTileVisuals(index);

        if (feedbackText != null)
            feedbackText.text = "";

        if (AreAllCorrectTilesSelected())
            CompleteGame();
    }

    private void UpdateTileVisuals(int index)
    {
        Cell cell = cells[index];

        if (cell == null || cell.button == null)
            return;

        bool isSelected = selected[index];

        cell.button.transform.localScale = isSelected
            ? cell.originalScale * selectedScale
            : cell.originalScale;

        if (cell.button.targetGraphic != null)
        {
            cell.button.targetGraphic.color = !isSelected
                ? normalColor
                : (cell.isCorrect ? correctColor : wrongColor);
        }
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
            presentationController.MiniGameFinished();
        else
            Debug.LogWarning("Assign the PresentationController.", this);
    }

    private void ResetGame()
    {
        completed = false;

        if (selected == null || selected.Length != cells.Length)
            selected = new bool[cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            selected[i] = false;
            UpdateTileVisuals(i);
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
            if (cell != null && cell.button != null && cell.clickListener != null)
                cell.button.onClick.RemoveListener(cell.clickListener);
        }
    }
}