using UnityEngine;
using UnityEngine.SceneManagement;

public class LostMenuController : MonoBehaviour
{
    void Start()
    {
        // Free the mouse and unpause, in case the game locked or paused them
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    public void TryAgain()
    {
        SceneManager.LoadScene("Main");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}