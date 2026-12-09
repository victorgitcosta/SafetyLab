using UnityEngine;

public class ButtonObjective : MonoBehaviour
{
    private bool isPressed;

    public void Press()
    {
        if (isPressed) return;

        isPressed = true;
        ObjectiveManager.Instance?.AddProgress(ObjectiveType.Button);
    }
}