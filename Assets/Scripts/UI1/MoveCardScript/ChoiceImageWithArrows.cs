using UnityEngine;
using UnityEngine.InputSystem;
public class ChoiceImageWithArrows : MonoBehaviour
{
    public float upY = 300f;
    public float downY = -300f;
    public float swipeSpeed = 800f;

    private RectTransform rectTransform;
    private float targetY;
    private bool choiceMade = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetY = rectTransform.anchoredPosition.y;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Accept only the first choice
        if (!choiceMade)
        {
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                targetY = upY;
                choiceMade = true;
            }
            else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            {
                targetY = downY;
                choiceMade = true;
            }
        }

        // Slide toward the selected position
        Vector2 position = rectTransform.anchoredPosition;
        position.y = Mathf.MoveTowards(
            position.y,
            targetY,
            swipeSpeed * Time.deltaTime
        );
        rectTransform.anchoredPosition = position;
    }
}