using UnityEngine;

public class ShowActivity : MonoBehaviour
{
    public GameObject[] activityPanels;

    public void Show(int index)
    {
        for (int i = 0; i < activityPanels.Length; i++)
        {
            activityPanels[i].SetActive(i == index);
        }
    }
}