using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSelectionManager : MonoBehaviour
{
    public static ItemSelectionManager Instance { get; private set; }

    public List<string> availableItems = new List<string>
    {
        "Нож",
        "Аптечка",
        "Еда",
        "Фонарь",
        "Компас",
        "Веревка",
        "Спички",
        "Антидот",
        "Бинты",
        "Топор"
    };

    public List<string> selectedItems = new List<string>();
    public int maxItems = 5;

    public Text selectedText;
    public Button startButton;

    void Awake()
    {
        Instance = this;
    }

    public void ToggleItem(string itemName)
    {
        if (selectedItems.Contains(itemName))
        {
            selectedItems.Remove(itemName);
        }
        else if (selectedItems.Count < maxItems)
        {
            selectedItems.Add(itemName);
        }

        UpdateSelectedText();
    }

    void UpdateSelectedText()
    {
        if (selectedText)
        {
            selectedText.text = $"Выбрано: {selectedItems.Count}/{maxItems}\n";
            selectedText.text += string.Join(", ", selectedItems);
        }
    }

    public void OnStartButtonClick()
    {
        if (selectedItems.Count == maxItems)
        {
            StartGame();
        }
    }

    void StartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.selectedItems = new List<string>(selectedItems);
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainGameScene");
    }

    void Start()
    {
        UpdateSelectedText();
        if (startButton)
        {
            startButton.onClick.AddListener(OnStartButtonClick);
        }
    }
}
