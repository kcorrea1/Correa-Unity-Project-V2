using UnityEngine;
using UnityEngine.InputSystem;

public class JumpImageWithArrows : MonoBehaviour
{
    public float upY = 300f;
    public float downY = -300f;

    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            SetY(upY);

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            SetY(downY);
    }

    void SetY(float y)
    {
        Vector2 position = rectTransform.anchoredPosition;
        position.y = y;
        rectTransform.anchoredPosition = position;
    }
}