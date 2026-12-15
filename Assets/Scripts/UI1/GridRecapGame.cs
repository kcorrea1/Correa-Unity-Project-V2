using System.Collections;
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

        [Header("Wrong-answer feedback")]
        [TextArea(2, 5)]
        public string wrongAnswerFeedback;

        public bool isCorrect;

        [System.NonSerialized] public UnityAction clickListener;
        [System.NonSerialized] public Vector3 originalScale;
        [System.NonSerialized] public Vector2 artworkOriginalPosition;
        [System.NonSerialized] public Coroutine struggleCoroutine;
    }

    [Header("Grid")]
    public Cell[] cells;

    [Header("UI")]
    public TMP_Text promptText;

    [TextArea(2, 5)]
    public string question;

    [Tooltip("Optional text used for game-completion feedback.")]
    public TMP_Text feedbackText;

    [Header("Wrong-answer feedback panel")]
    [Tooltip("Panel to show when a wrong cell is selected.")]
    public GameObject wrongAnswerPanel;

    [Tooltip("Text component inside the wrong-answer panel.")]
    public TMP_Text wrongAnswerPanelText;

    [Header("Completion feedback panel")]
    [Tooltip("Panel to show after all correct cells are selected.")]
    public GameObject completionFeedbackPanel;

    [Min(0f)]
    [Tooltip("Delay in seconds before the completion feedback panel appears.")]
    public float completionPanelDelay = 0f;

    [Header("Wrong-answer comparison images")]
    [Tooltip("First panel image. Assign this image in the Inspector.")]
    public Image comparisonImage;

    [Tooltip("Sprite displayed in the first panel image.")]
    public Sprite comparisonSprite;

    [Tooltip("Second panel image. Displays the artwork from the wrong cell clicked.")]
    public Image selectedTileFeedbackImage;

    [Header("Feedback panel slide animation")]
    [Min(0f)]
    [Tooltip("Time to wait before the wrong-answer panel starts sliding in, in seconds.")]
    public float panelSlideDelay = 0f;

    [Min(0.01f)]
    public float panelSlideDuration = 0.35f;

    [Tooltip("Distance below the panel's resting position where it starts, in UI units.")]
    public float panelSlideOffset = 600f;

    [Header("Completion")]
    public PresentationController presentationController;
    public UIConfetti confetti;

    [Header("Button colors")]
    public Color normalColor = Color.white;
    public Color correctColor = Color.green;
    public Color wrongColor = Color.red;

    [Header("Selection size")]
    [Range(0.75f, 1f)]
    public float selectedScale = 0.93f;

    [Header("Wrong-answer struggle")]
    public float struggleDistance = 10.9f;
    public float struggleSpeed = 10f;
    public float wobbleAmount = 2f;

    private bool[] selected;
    private bool completed;

    private Coroutine panelSlideCoroutine;
    private Coroutine completionPanelCoroutine;
    private RectTransform wrongAnswerPanelRect;
    private Vector2 panelShownPosition;
    private bool panelPositionCached;

    private void Awake()
    {
        if (cells == null)
            cells = new Cell[0];

        selected = new bool[cells.Length];

        CachePanelPosition();

        if (completionFeedbackPanel != null)
            completionFeedbackPanel.SetActive(false);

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
                {
                    Debug.LogWarning(
                        $"Grid cell {i}: assign the Button's Target Graphic.",
                        cell.button
                    );
                }
            }
            else
            {
                Debug.LogWarning($"Grid cell {i}: assign a Button.", this);
            }

            if (cell.artworkImage != null)
            {
                cell.artworkOriginalPosition =
                    cell.artworkImage.rectTransform.anchoredPosition;
            }

            SetTileArtwork(cell, i);
        }
    }

    private void CachePanelPosition()
    {
        if (wrongAnswerPanel == null)
            return;

        wrongAnswerPanelRect =
            wrongAnswerPanel.GetComponent<RectTransform>();

        if (wrongAnswerPanelRect != null)
        {
            panelShownPosition = wrongAnswerPanelRect.anchoredPosition;
            panelPositionCached = true;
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

        Cell cell = cells[index];
        if (cell == null)
            return;

        selected[index] = !selected[index];
        UpdateTileVisuals(index);

        if (selected[index] && !cell.isCorrect)
        {
            ShowWrongAnswerFeedback(cell);
            StartWrongAnswerStruggle(cell);
        }

        if (selected[index] && cell.isCorrect)
        {
            HideWrongAnswerPanel();

            if (confetti != null)
            {
                RectTransform emitter = cell.artworkImage != null
                    ? cell.artworkImage.rectTransform
                    : (cell.button != null
                        ? cell.button.GetComponent<RectTransform>()
                        : null);

                if (emitter != null)
                    confetti.PlayAt(emitter);
            }
        }

        if (feedbackText != null)
            feedbackText.text = "";

        if (AreAllCorrectTilesSelected())
            CompleteGame();
    }

    private void ShowWrongAnswerFeedback(Cell cell)
    {
        if (wrongAnswerPanelText != null)
            wrongAnswerPanelText.text = cell.wrongAnswerFeedback;

        if (comparisonImage != null)
        {
            comparisonImage.sprite = comparisonSprite;
            comparisonImage.enabled = comparisonSprite != null;
        }

        if (selectedTileFeedbackImage != null)
        {
            Sprite clickedSprite = cell.artworkImage != null
                ? cell.artworkImage.sprite
                : cell.tileSprite;

            selectedTileFeedbackImage.sprite = clickedSprite;
            selectedTileFeedbackImage.enabled = clickedSprite != null;
        }

        if (wrongAnswerPanel == null)
            return;

        CachePanelPosition();

        if (panelSlideCoroutine != null)
            StopCoroutine(panelSlideCoroutine);

        wrongAnswerPanel.SetActive(true);

        if (wrongAnswerPanelRect != null && panelPositionCached)
            panelSlideCoroutine = StartCoroutine(SlidePanelIn());
    }

    private IEnumerator SlidePanelIn()
    {
        Vector2 startPosition =
            panelShownPosition + Vector2.down * panelSlideOffset;

        wrongAnswerPanelRect.anchoredPosition = startPosition;

        if (panelSlideDelay > 0f)
            yield return new WaitForSecondsRealtime(panelSlideDelay);

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, panelSlideDuration);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);

            wrongAnswerPanelRect.anchoredPosition = Vector2.Lerp(
                startPosition,
                panelShownPosition,
                easedProgress
            );

            yield return null;
        }

        wrongAnswerPanelRect.anchoredPosition = panelShownPosition;
        panelSlideCoroutine = null;
    }

    /// <summary>
    /// Connect this method to the wrong-answer panel's Close button OnClick event.
    /// </summary>
    public void HideWrongAnswerPanel()
    {
        if (panelSlideCoroutine != null)
        {
            StopCoroutine(panelSlideCoroutine);
            panelSlideCoroutine = null;
        }

        if (wrongAnswerPanelRect != null && panelPositionCached)
            wrongAnswerPanelRect.anchoredPosition = panelShownPosition;

        if (wrongAnswerPanel != null)
            wrongAnswerPanel.SetActive(false);
    }

    private void StartWrongAnswerStruggle(Cell cell)
    {
        if (cell.artworkImage == null)
            return;

        if (cell.struggleCoroutine != null)
            StopCoroutine(cell.struggleCoroutine);

        cell.struggleCoroutine = StartCoroutine(WrongAnswerStruggle(cell));
    }

    private IEnumerator WrongAnswerStruggle(Cell cell)
    {
        RectTransform artworkRect = cell.artworkImage.rectTransform;
        float elapsed = 0f;

        const float duration = 0.6f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.PingPong(elapsed * struggleSpeed, 1f);
            float wobble =
                Mathf.Sin(elapsed * struggleSpeed * 8f) * wobbleAmount;

            artworkRect.anchoredPosition =
                cell.artworkOriginalPosition + new Vector2(
                    wobble,
                    -struggleDistance * progress
                );

            yield return null;
        }

        artworkRect.anchoredPosition = cell.artworkOriginalPosition;
        cell.struggleCoroutine = null;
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
        HideWrongAnswerPanel();

        if (feedbackText != null)
            feedbackText.text = "Correct! Select Continue to move on.";

        if (presentationController != null)
            presentationController.MiniGameFinished();
        else
            Debug.LogWarning("Assign the PresentationController.", this);

        if (completionFeedbackPanel != null)
            completionPanelCoroutine = StartCoroutine(ShowCompletionPanelAfterDelay());
    }

    private IEnumerator ShowCompletionPanelAfterDelay()
    {
        if (completionPanelDelay > 0f)
            yield return new WaitForSecondsRealtime(completionPanelDelay);

        if (completionFeedbackPanel != null)
            completionFeedbackPanel.SetActive(true);

        completionPanelCoroutine = null;
    }

    private void ResetGame()
    {
        completed = false;

        if (completionPanelCoroutine != null)
        {
            StopCoroutine(completionPanelCoroutine);
            completionPanelCoroutine = null;
        }

        if (selected == null || selected.Length != cells.Length)
            selected = new bool[cells.Length];

        HideWrongAnswerPanel();

        if (completionFeedbackPanel != null)
            completionFeedbackPanel.SetActive(false);

        for (int i = 0; i < cells.Length; i++)
        {
            selected[i] = false;

            if (cells[i] != null)
            {
                if (cells[i].struggleCoroutine != null)
                {
                    StopCoroutine(cells[i].struggleCoroutine);
                    cells[i].struggleCoroutine = null;
                }

                if (cells[i].artworkImage != null)
                {
                    cells[i].artworkImage.rectTransform.anchoredPosition =
                        cells[i].artworkOriginalPosition;
                }

                UpdateTileVisuals(i);
            }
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
            if (cell == null)
                continue;

            if (cell.struggleCoroutine != null)
                StopCoroutine(cell.struggleCoroutine);

            if (cell.button != null && cell.clickListener != null)
                cell.button.onClick.RemoveListener(cell.clickListener);
        }
    }
}