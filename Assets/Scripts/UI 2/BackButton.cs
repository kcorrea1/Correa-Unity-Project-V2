using UnityEngine;

public class BackButton : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    public void GoBack()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}