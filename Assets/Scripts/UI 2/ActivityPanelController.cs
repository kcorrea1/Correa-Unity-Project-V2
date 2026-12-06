using TMPro;
using UnityEngine;

public class ActivityPanelController : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;

    [Header("Changing panel text")]
    [SerializeField] private int panelWithChangingText = 2;
    [SerializeField] private TMP_Text changingText;
    [SerializeField] private string[] messages;

    private int currentPanelIndex = 0;
    private int messageIndex = 0;

    private void Start()
    {
        ShowPanel(currentPanelIndex);
    }

    public void NextPanel()
    {
        currentPanelIndex = (currentPanelIndex + 1) % panels.Length;
        ShowPanel(currentPanelIndex);
    }

    private void ShowPanel(int index)
    {
        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].SetActive(i == index);
        }

        if (index == panelWithChangingText &&
            changingText != null &&
            messages.Length > 0)
        {
            changingText.text = messages[messageIndex];
            messageIndex = (messageIndex + 1) % messages.Length;
        }
    }
}