using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private SanityComponent sanityComponent;
    [SerializeField] private string mainMenuScene = "1 Start Scene";

    private bool gameEnded = false;

    private void OnEnable()
    {
        sanityComponent.OnSanityReachedZero += GameOver;
    }

    private void OnDisable()
    {
        sanityComponent.OnSanityReachedZero -= GameOver;
    }

    private void GameOver()
    {
        EndGame(false);
    }

    public void WinGame()
    {
        EndGame(true);
    }

    private void EndGame(bool won)
    {
        if (gameEnded)
            return;

        gameEnded = true;

        SceneManager.LoadScene(mainMenuScene);
    }
}
