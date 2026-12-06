using UnityEngine;
using UnityEngine.InputSystem;

public class MoveImageWithArrows : MonoBehaviour
{
    public float speed = 300f;
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        Vector2 movement = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed)
            movement.y += 1f; // Positive Y: up

        if (Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1f; // Negative Y: down

        rectTransform.anchoredPosition += movement * speed * Time.deltaTime;
    }
}