using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class ShootoutSceneManager : MonoBehaviour
{
    public static ShootoutSceneManager Instance { get; private set; }

    [Header("Игрок")]
    public Transform player;
    public float playerSpeed = 5f;
    public int playerAmmo = 10;
    public int maxAmmo = 10;

    [Header("Враги")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int totalEnemies = 5;
    public int currentEnemiesRemaining = 5;
    public float enemySpeed = 2f;
    public float enemyStopDistance = 9f;
    public float enemyShootInterval = 5f;

    [Header("UI")]
    public Text ammoText;
    public Text enemiesText;

    [Header("Пули")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 12f;

    private List<Transform> activeEnemies = new List<Transform>();
    private bool shootoutActive = true;
    private float enemyShootTimer = 0f;
    private Vector3 lastMoveDirection = Vector3.right;
    private float shootoutTimer = 0f;
    private float shootoutMaxTime = 10f;
    private bool timeoutTriggered = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentEnemiesRemaining = totalEnemies;
        SpawnEnemies();
        UpdateUI();
    }

    void Update()
    {
        if (!shootoutActive) return;

        shootoutTimer += Time.deltaTime;

        if (shootoutTimer >= shootoutMaxTime && !timeoutTriggered && activeEnemies.Count > 0)
        {
            timeoutTriggered = true;
            TimeoutEscape();
            return;
        }

        MovePlayer();
        MoveEnemies();

        enemyShootTimer += Time.deltaTime;
        if (enemyShootTimer >= enemyShootInterval)
        {
            enemyShootTimer = 0f;
            foreach (Transform enemy in activeEnemies)
            {
                if (enemy != null)
                    EnemyShoot(enemy);
            }
        }
        
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Mouse0))
        {
            PlayerShoot();
        }
    }

    void MovePlayer()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX = 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveY = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveY = -1f;
        
        if (moveX != 0 || moveY != 0)
        {
            lastMoveDirection = new Vector3(moveX, moveY, 0).normalized;
        }

        Vector3 movement = new Vector3(moveX, moveY, 0) * playerSpeed * Time.deltaTime;
        player.Translate(movement);

        Vector3 pos = player.position;
        pos.x = Mathf.Clamp(pos.x, -8f, 8f);
        pos.y = Mathf.Clamp(pos.y, -4f, 4f);
        player.position = pos;
    }

    void MoveEnemies()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            Transform enemy = activeEnemies[i];
            if (enemy == null)
            {
                activeEnemies.RemoveAt(i);
                continue;
            }

            float distanceToPlayer = Vector3.Distance(enemy.position, player.position);

            if (distanceToPlayer > enemyStopDistance)
            {
                Vector3 direction = (player.position - enemy.position).normalized;
                enemy.position += direction * enemySpeed * Time.deltaTime;
            }
        }
    }

    void PlayerShoot()
    {
        if (playerAmmo <= 0) return;

        playerAmmo--;

        GameObject bullet = Instantiate(bulletPrefab, player.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = lastMoveDirection * bulletSpeed;
        bullet.tag = "Bullet";

        UpdateUI();

        if (playerAmmo == 0 && activeEnemies.Count > 0)
        {
            Debug.Log("Кончились патроны!");
        }
    }

    void EnemyShoot(Transform enemy)
    {
        if (!shootoutActive) return;

        Vector3 shootDir = (player.position - enemy.position).normalized;
        
        GameObject bullet = Instantiate(bulletPrefab, enemy.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = shootDir * 10f;
        bullet.tag = "EnemyBullet";

        Debug.Log("Враг стреляет!");
    }

    public void OnPlayerBulletHit(Transform enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            Destroy(enemy.gameObject);
            activeEnemies.Remove(enemy);
            currentEnemiesRemaining--;
            Debug.Log("Враг уничтожен!");
            UpdateUI();

            if (currentEnemiesRemaining <= 0)
            {
                WinShootout();
            }
        }
    }

    public void OnEnemyBulletHit()
    {
        if (!shootoutActive || GameManager.Instance == null) return;

        GameManager.Instance.playerHealth -= 50;

        if (GameManager.Instance.playerHealth <= 0)
        {
            GameManager.Instance.playerHealth = 0;
            GameManager.Instance.isGameOver = true;
            NotificationSceneManager.Show("Вы погибли!", "GameOverScene");
        }
        else
        {
            string[] messages = new string[] {
                "В вас попали!\n-50 здоровья",
                "Вы ранены!"
            };
            NotificationSceneManager.Show(messages, "ShootoutScene");
        }
    }

    void SpawnEnemies()
    {
        for (int i = 0; i < totalEnemies; i++)
        {
            if (spawnPoints.Length > 0)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
                activeEnemies.Add(enemy.transform);
            }
        }
    }

    void WinShootout()
    {
        shootoutActive = false;
        
        if (GameManager.Instance != null)
            GameManager.Instance.threatDistance += 50f;

        string[] messages = new string[] {
            "Все враги уничтожены!\nОхотники отступили.",
            "Вы получили: 5 патронов"
        };
        NotificationSceneManager.Show(messages, "MainGameScene");
    }

    void LoseShootout()
    {
        shootoutActive = false;
        if (GameManager.Instance != null)
            GameManager.Instance.isGameOver = true;
        NotificationSceneManager.Show("Вы погибли!", "GameOverScene");
    }

    void TimeoutEscape()
    {
        shootoutActive = false;
        
        if (GameManager.Instance != null)
            GameManager.Instance.threatDistance += 30f;

        string[] messages = new string[] {
            "Охотники потеряли вас!",
            "Время вышло"
        };
        NotificationSceneManager.Show(messages, "MainGameScene");
    }

    void UpdateUI()
    {
        if (ammoText) ammoText.text = $"Патроны: {playerAmmo}";
        if (enemiesText) enemiesText.text = $"Врагов осталось: {currentEnemiesRemaining}";
    }
}
