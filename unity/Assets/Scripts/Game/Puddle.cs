using UnityEngine;

public class Puddle : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Broom"))
        {
            ObjectiveManager.Instance?.AddProgress(ObjectiveType.Puddle);
            Destroy(gameObject);
        }
    }


}
