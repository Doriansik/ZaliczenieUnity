using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject TutorialPanel;
    [SerializeField] private GameObject InventoryPanel;

    public void OnStartGame()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene(2);
    }

    public void OnStartGameInGame()
    {
        if (TutorialPanel != null)
        {
            TutorialPanel.SetActive(false);
        }
        if(InventoryPanel != null)
        {
            InventoryPanel.SetActive(true);
        }
        Time.timeScale = 1f;
    }

    public void OnCredits()
    {
        SceneManager.LoadScene(1);
    }

    public void OnQuitCredits()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
