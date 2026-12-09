using UnityEngine;

public class CollectibleItem: MonoBehaviour
{
    [SerializeField] private string itemName;

    private bool collected = false;

    public void Collect()
    {
        if (collected) return;

        collected = true;

        string collectedName = string.IsNullOrEmpty(itemName)
            ? gameObject.name : itemName;

        GameResultData.AddItem(collectedName);
        ObjectiveManager.Instance?.AddProgress(ObjectiveType.Collectible);
        gameObject.SetActive(false);
    }
}
