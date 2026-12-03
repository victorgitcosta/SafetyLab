using System.Collections.Generic;
using UnityEngine;

public static class GameResultData
{
    public static System.Collections.Generic.List<string> CollectedItems =
        new System.Collections.Generic.List<string>();

    public static void AddItem(string itemName)
    {
        if (!CollectedItems.Contains(itemName))
        {
            CollectedItems.Add(itemName);

            Debug.Log("Item collected: " + itemName);
        }
    }

    public static void ResetItems()
    {
        CollectedItems.Clear();
    }
}