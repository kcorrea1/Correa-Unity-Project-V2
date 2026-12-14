using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class CharacterPopUp : MonoBehaviour
{
    [SerializeField, Min(0f)] private float riseDistance = 20f;
    [SerializeField, Min(0.01f)] private float duration = 1.2f;
    [SerializeField] private GameObject textBox;

    private RectTransform rect;
    private Vector2 restingPosition;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        restingPosition = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        if (textBox != null)
            textBox.SetActive(false);

        Vector2 startPosition = restingPosition - Vector2.up * riseDistance;
        rect.anchoredPosition = startPosition;
        StartCoroutine(Rise(startPosition));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        rect.anchoredPosition = restingPosition;
    }

    private IEnumerator Rise(Vector2 startPosition)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            rect.anchoredPosition = Vector2.Lerp(startPosition, restingPosition, eased);
        }

        rect.anchoredPosition = restingPosition;

        if (textBox != null)
            textBox.SetActive(true);
    }
}