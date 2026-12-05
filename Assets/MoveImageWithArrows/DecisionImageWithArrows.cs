using UnityEngine;

public class DecisionImageWithArrows : MonoBehaviour
{public float upY = 700f;
    public float downY = -700f;
    public float swipeSpeed = 800f;

    private RectTransform rectTransform;
    private float startY;
    private float targetY;
    private bool choiceMade;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startY = rectTransform.anchoredPosition.y;
        targetY = startY;
    }

    void Update()
    {
        Vector2 position = rectTransform.anchoredPosition;
        position.y = Mathf.MoveTowards(position.y, targetY, swipeSpeed * Time.deltaTime);
        rectTransform.anchoredPosition = position;
    }

    // Called by the game script after it checks the answer.
    public bool MakeChoice(bool choseUp)
    {
        if (choiceMade) return false;

        choiceMade = true;
        targetY = choseUp ? upY : downY;
        return true;
    }

    // Called when the next card/round starts.
    public void ResetCard()
    {
        rectTransform.anchoredPosition = new Vector2(
            rectTransform.anchoredPosition.x, startY);
        targetY = startY;
        choiceMade = false;
    }
}
