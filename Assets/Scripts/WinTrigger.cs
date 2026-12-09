using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.TryGetComponent<PetiteFilleDetector>(out var _))
        {
            gameManager.WinGame();
        }
    }
}
