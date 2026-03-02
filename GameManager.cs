using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int currentDay = 1;
    public int currentHour = 8;
    public float playerHealth = 100f;
    public float playerHunger = 100f;
    public float playerRest = 100f;
    public float playerThirst = 100f;
    public float threatDistance = 100f;
    public float playerProgress = 0f;
    public float goalDistance = 1000f;
    public List<string> selectedItems = new List<string>();
    public bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AdvanceTime(int hours)
    {
        currentHour += hours;
        if (currentHour >= 24)
        {
            currentHour -= 24;
            currentDay++;
        }
    }

    public bool CheckAmbush()
    {
        if (threatDistance <= 0) return true;

        float ambushChance = 0f;
        if (threatDistance < 30f) ambushChance = 0.3f;
        else if (threatDistance < 50f) ambushChance = 0.15f;
        else if (threatDistance < 80f) ambushChance = 0.05f;

        return Random.value < ambushChance;
    }

    public void MovePlayer(float distance, bool isRunning)
    {
        float actualDistance = isRunning ? distance * 1.5f : distance;
        playerProgress += actualDistance;
        threatDistance -= actualDistance * 0.8f;
        if (threatDistance < 0) threatDistance = 0;
    }

    public void TakeDamage(float damage)
    {
        playerHealth -= damage;
        if (playerHealth <= 0)
        {
            playerHealth = 0;
            isGameOver = true;
        }
    }

    public void RestoreStats(float health, float hunger, float rest, float thirst)
    {
        playerHealth = Mathf.Min(100f, playerHealth + health);
        playerHunger = Mathf.Min(100f, playerHunger + hunger);
        playerRest = Mathf.Min(100f, playerRest + rest);
        playerThirst = Mathf.Min(100f, playerThirst + thirst);
    }

    public bool CheckWin()
    {
        return playerProgress >= goalDistance;
    }
}
