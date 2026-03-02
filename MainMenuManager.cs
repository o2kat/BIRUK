using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public Button startButton;
    public Button exitButton;

    void Start()
    {
        Debug.Log("=== MainMenuManager Start ===");

        if (startButton != null)
        {
            Debug.Log("StartButton найден: " + startButton.name);
            Debug.Log("Interactable: " + startButton.interactable);
            
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(StartGame);
        }

        if (exitButton != null)
        {
            Debug.Log("ExitButton найден: " + exitButton.name);
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(ExitGame);
        }
    }

    void StartGame()
    {
        Debug.Log("=== StartGame вызван ===");
        SceneManager.LoadScene("ItemSelectionScene");
    }

    void ExitGame()
    {
        Debug.Log("=== ExitGame вызван ===");
        Application.Quit();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }
    }
}
