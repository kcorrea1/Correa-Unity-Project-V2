using UnityEngine;

public class TumorViewer : MonoBehaviour
{
    [SerializeField] private GameObject[] featureCards;

    public void SelectFeature(int index)
    {
        for (int i = 0; i < featureCards.Length; i++)
            featureCards[i].SetActive(i == index);
    }
}