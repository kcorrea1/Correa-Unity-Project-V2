using UnityEngine;
using UnityEngine.UI;

public class ToggleCard : MonoBehaviour
{
    [Header("Card faces")]
    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;

    [Header("Artwork sprites")]
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;

    [Header("Click")]
    [SerializeField] private Button cardButton;

    private bool isFlipped;

    private void Awake()
    {
        ApplySprite(front, frontSprite);
        ApplySprite(back, backSprite);

        if (cardButton == null)
            cardButton = GetComponent<Button>();

        ResetCard();

        if (cardButton != null)
            cardButton.onClick.AddListener(Flip);
        else
            Debug.LogWarning("Assign a Button component to Card Button.", this);
    }

    private void OnDestroy()
    {
        if (cardButton != null)
            cardButton.onClick.RemoveListener(Flip);
    }

    private void ApplySprite(GameObject face, Sprite sprite)
    {
        if (face == null || sprite == null)
            return;

        Image image = face.GetComponentInChildren<Image>(true);

        if (image != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
        }
        else
        {
            Debug.LogWarning($"No UI Image found under {face.name}.", face);
        }
    }

    public void Flip()
    {
        if (front == null || back == null)
        {
            Debug.LogWarning("Assign both card faces in the Inspector.", this);
            return;
        }

        isFlipped = !isFlipped;
        front.SetActive(!isFlipped);
        back.SetActive(isFlipped);
    }

    public void ResetCard()
    {
        isFlipped = false;

        if (front != null) front.SetActive(true);
        if (back != null) back.SetActive(false);
    }
}
