using TMPro;
using UnityEngine;

public class FeatureCardView : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;

    public void SetContent(string title, string description)
    {
        titleText.text = title;
        descriptionText.text = description;
    }
}