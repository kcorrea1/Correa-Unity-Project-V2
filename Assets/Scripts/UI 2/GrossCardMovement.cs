using UnityEngine;
using UnityEngine.InputSystem;

public class GrossCardMovement : MonoBehaviour
{
    public float upY = 700f;
    public float downY = -700f;
    public float swipeSpeed = 800f;

    private RectTransform rectTransform;
    private float startY;
    private float targetY;
    private bool choiceMade;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform == null)
        {
            Debug.LogError(
                "GrossCardMovement needs to be on a UI object with a RectTransform.",
                this
            );
            enabled = false;
            return;
        }

        startY = rectTransform.anchoredPosition.y;
        targetY = startY;
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
                MakeChoice(true);
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
                MakeChoice(false);
        }

        Vector2 position = rectTransform.anchoredPosition;
        position.y = Mathf.MoveTowards(
            position.y,
            targetY,
            swipeSpeed * Time.deltaTime
        );
        rectTransform.anchoredPosition = position;
    }

    public bool MakeChoice(bool choseUp)
    {
        if (choiceMade)
            return false;

        choiceMade = true;
        targetY = choseUp ? upY : downY;
        return true;
    }

    public void ResetCard()
    {
        if (rectTransform == null)
            return;

        Vector2 position = rectTransform.anchoredPosition;
        position.y = startY;
        rectTransform.anchoredPosition = position;

        targetY = startY;
        choiceMade = false;
    }
}