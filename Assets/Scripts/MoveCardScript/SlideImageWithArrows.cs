using UnityEngine;
using UnityEngine.InputSystem;
public class SlideImageWithArrows : MonoBehaviour

{
    public float upY = 300f;
    public float downY = -300f;
    public float swipeSpeed = 800f;

    private RectTransform rectTransform;
    private float targetY;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetY = rectTransform.anchoredPosition.y;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            targetY = upY;

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            targetY = downY;

        Vector2 position = rectTransform.anchoredPosition;
        position.y = Mathf.MoveTowards(
            position.y,
            targetY,
            swipeSpeed * Time.deltaTime
        );
        rectTransform.anchoredPosition = position;
    }
}