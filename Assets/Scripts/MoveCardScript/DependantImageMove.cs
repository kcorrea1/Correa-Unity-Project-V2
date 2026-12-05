using UnityEngine;

public class DependantImageMove : MonoBehaviour
{
    public float upY = 700f;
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

    public bool MakeChoice(bool choseUp)
    {
        if (choiceMade) return false;

        choiceMade = true;
        targetY = choseUp ? upY : downY;
        return true;
    }

    public void ResetCard()
    {
        Vector2 position = rectTransform.anchoredPosition;
        position.y = startY;
        rectTransform.anchoredPosition = position;

        targetY = startY;
        choiceMade = false;
    }
}