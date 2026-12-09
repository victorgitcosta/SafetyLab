using UnityEngine;

public class SocketObjective : MonoBehaviour
{
    private bool isFilled;

    public void OnPlaced()
    {
        if (isFilled) return;

        isFilled = true;
        ObjectiveManager.Instance?.AddProgress(ObjectiveType.Socket);
    }

    public void OnRemoved()
    {
        if (!isFilled) return;

        isFilled = false;
        ObjectiveManager.Instance?.RemoveProgress(ObjectiveType.Socket);
    }
}