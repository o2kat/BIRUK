using UnityEngine;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    public Button mainMenuButton;

    void Start()
    {
        if (mainMenuButton)
            mainMenuButton.onClick.AddListener(GoToMainMenu);
    }

    void GoToMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
    }
}
