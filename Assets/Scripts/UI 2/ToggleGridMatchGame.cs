using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ToggleGridMatchGame : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(TogglePanel);
    }

    public void TogglePanel()
    {
        if (panel != null)
            panel.SetActive(!panel.activeSelf);
        else
            Debug.LogWarning("Panel hasn't been assigned.", this);
    }

    public void ClosePanel()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}
