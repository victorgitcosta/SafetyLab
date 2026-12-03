using UnityEngine;
using TMPro;

public class GameResultController : MonoBehaviour
{
    [SerializeField] private TMP_Text collectedItemsText;
    [SerializeField] private TMP_Text scoreText;


    private void Start()
    {
        GameResultData.ResetItems();

        // Your existing game initialization code
    }

    public void DisplayResults()
    {
        collectedItemsText.text = "Collected Items:\n\n";

        foreach (string item in GameResultData.CollectedItems)
        {
            collectedItemsText.text += "- " + item + "\n";
        }

        if (GameResultData.CollectedItems.Count == 0)
        {
            collectedItemsText.text += "No items collected.";
        }

        scoreText.text = "Items collected: " +
            GameResultData.CollectedItems.Count + "/3";
    }


}