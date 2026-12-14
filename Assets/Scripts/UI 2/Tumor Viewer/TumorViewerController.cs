using UnityEngine;
using UnityEngine.UI;

public class TumorViewerController : MonoBehaviour
{
    [Header("Card Image")]
    [SerializeField] private Image imageSlot;
    [SerializeField] private Sprite tumorImage;

    private void Awake()
    {
        DisplayTumorImage();
    }

    public void DisplayTumorImage()
    {
        if (imageSlot == null)
        {
            Debug.LogError("Assign the Image Slot in the Inspector.", this);
            return;
        }

        if (tumorImage == null)
        {
            Debug.LogError("Assign a tumor image Sprite in the Inspector.", this);
            return;
        }

        imageSlot.sprite = tumorImage;
        imageSlot.enabled = true;
    }
}
