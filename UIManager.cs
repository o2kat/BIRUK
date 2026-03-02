using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Параметры игрока (текст)")]
    public Text healthText;
    public Text hungerText;
    public Text restText;
    public Text thirstText;

    [Header("Прогресс и угроза (текст)")]
    public Text progressText;
    public Text threatText;
    public bool showThreatText = true;

    [Header("Время")]
    public Text dayText;
    public Text hoursLeftText;

    [Header("Панели")]
    public GameObject actionPanel;
    public GameObject statsPanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowAllPanels();
        UpdateAllUI();
    }

    public void ShowAllPanels()
    {
        if (actionPanel) actionPanel.SetActive(true);
        if (statsPanel) statsPanel.SetActive(true);
    }

    public void UpdateAllUI()
    {
        var gm = GameManager.Instance;

        if (healthText) healthText.text = $"Здоровье: {gm.playerHealth:F0}%";
        if (hungerText) hungerText.text = $"Голод: {gm.playerHunger:F0}%";
        if (restText) restText.text = $"Отдых: {gm.playerRest:F0}%";
        if (thirstText) thirstText.text = $"Жажда: {gm.playerThirst:F0}%";

        if (progressText) progressText.text = $"До цели: {gm.goalDistance - gm.playerProgress:F0} км";
        if (threatText && showThreatText) threatText.text = $"Преследование: {gm.threatDistance:F0} м";

        int hoursLeft = 20 - gm.currentHour;
        if (hoursLeft < 0) hoursLeft = 0;
        
        if (dayText) dayText.text = $"День: {gm.currentDay}";
        if (hoursLeftText) hoursLeftText.text = $"Часов осталось: {hoursLeft}";
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void ShowWin()
    {
        if (winPanel) winPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
