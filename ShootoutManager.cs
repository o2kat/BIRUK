using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ShootoutManager : MonoBehaviour
{
    public static ShootoutManager Instance { get; private set; }

    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI playerHealthText;
    public TextMeshProUGUI enemyHealthText;
    public Button shootButton;
    public Button hideButton;
    public Button runAwayButton;

    private float playerHealth = 100f;
    private float enemyHealth = 100f;
    private bool playerTurn = true;
    private bool shootoutActive = true;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (shootButton) shootButton.onClick.AddListener(PlayerShoot);
        if (hideButton) hideButton.onClick.AddListener(PlayerHide);
        if (runAwayButton) runAwayButton.onClick.AddListener(PlayerRun);

        UpdateUI();
    }

    void PlayerShoot()
    {
        if (!shootoutActive || !playerTurn) return;

        float hitChance = 0.7f;
        if (Random.value < hitChance)
        {
            float damage = Random.Range(20f, 40f);
            enemyHealth -= damage;
            statusText.text = $"Вы попали! -{(int)damage} здоровья врага";
        }
        else
        {
            statusText.text = "Вы промахнулись!";
        }

        playerTurn = false;
        StartCoroutine(EnemyTurn());
    }

    void PlayerHide()
    {
        if (!shootoutActive || !playerTurn) return;

        if (Random.value < 0.6f)
        {
            statusText.text = "Вы спрятались! Враг не стреляет";
            playerTurn = false;
            StartCoroutine(EnemyTurn());
        }
        else
        {
            statusText.text = "Вас заметили!";
            playerTurn = false;
            StartCoroutine(EnemyTurn());
        }
    }

    void PlayerRun()
    {
        if (!shootoutActive || !playerTurn) return;

        if (Random.value < 0.4f)
        {
            statusText.text = "Вы сбежали!";
            shootoutActive = false;
            GameManager.Instance.threatDistance += 30f;
            Invoke("ReturnToGame", 2f);
        }
        else
        {
            statusText.text = "Не удалось сбежать! Враг стреляет";
            float damage = Random.Range(15f, 30f);
            playerHealth -= damage;
            playerTurn = false;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(1f);

        if (!shootoutActive) yield break;

        if (Random.value < 0.5f)
        {
            float damage = Random.Range(10f, 25f);
            playerHealth -= damage;
            statusText.text = $"Враг стреляет! -{(int)damage} вашего здоровья";
        }
        else
        {
            statusText.text = "Враг промахнулся!";
        }

        CheckGameOver();
        playerTurn = true;
        UpdateUI();
    }

    void CheckGameOver()
    {
        if (playerHealth <= 0)
        {
            playerHealth = 0;
            shootoutActive = false;
            statusText.text = "Вы погибли в перестрелке!";
            GameManager.Instance.isGameOver = true;
            Invoke("ShowGameOver", 2f);
        }
        else if (enemyHealth <= 0)
        {
            enemyHealth = 0;
            shootoutActive = false;
            statusText.text = "Враг побеждён!";
            GameManager.Instance.threatDistance += 50f;
            Invoke("ReturnToGame", 2f);
        }
    }

    void ReturnToGame()
    {
        GameManager.Instance.playerHealth = playerHealth;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainGameScene");
    }

    void ShowGameOver()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameOverScene");
    }

    void UpdateUI()
    {
        if (playerHealthBar) playerHealthBar.value = playerHealth;
        if (enemyHealthBar) enemyHealthBar.value = enemyHealth;
        if (playerHealthText) playerHealthText.text = $"Здоровье: {playerHealth:F0}";
        if (enemyHealthText) enemyHealthText.text = $"Враг: {enemyHealth:F0}";
    }
}
