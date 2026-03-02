using UnityEngine;
using UnityEngine.UI;

public class SimpleSceneManager : MonoBehaviour
{
    public Button mainMenuButton;
    public Text titleText;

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
