using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public int ammo = 0;
    public int rawMeat = 0;
    public int cookedMeat = 0;
    public int sticks = 0;
    public int flaskWater = 0;
    public bool hasFlask = false;

    public List<string> selectedItems = new List<string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFromSelection();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeFromSelection()
    {
        if (GameManager.Instance != null && GameManager.Instance.selectedItems != null)
        {
            foreach (string item in GameManager.Instance.selectedItems)
            {
                switch (item)
                {
                    case "Нож":
                        break;
                    case "Аптечка":
                        break;
                    case "Еда":
                        cookedMeat += 2;
                        break;
                    case "Фляга":
                        hasFlask = true;
                        flaskWater = 3;
                        break;
                    case "Компас":
                        break;
                    case "Веревка":
                        break;
                    case "Спички":
                        break;
                    case "Антидот":
                        break;
                    case "Бинты":
                        break;
                    case "Топор":
                        break;
                }
            }
        }
    }

    public void AddItem(string item)
    {
        switch (item)
        {
            case "Патроны":
                ammo += 3;
                break;
            case "Еда":
                cookedMeat += 1;
                break;
            case "Сырое мясо":
                rawMeat += 1;
                break;
            case "Палки":
                sticks += 3;
                break;
            case "Фляга":
                hasFlask = true;
                flaskWater = 2;
                break;
        }
    }

    public bool UseFlask()
    {
        if (hasFlask && flaskWater > 0)
        {
            flaskWater--;
            GameManager.Instance.playerThirst = Mathf.Min(100f, GameManager.Instance.playerThirst + 40);
            return true;
        }
        return false;
    }

    public bool EatFood()
    {
        if (cookedMeat > 0)
        {
            cookedMeat--;
            GameManager.Instance.playerHunger = Mathf.Min(100f, GameManager.Instance.playerHunger + 30);
            return true;
        }
        return false;
    }

    public bool UseRawMeatOnFire()
    {
        if (rawMeat > 0)
        {
            rawMeat--;
            cookedMeat++;
            return true;
        }
        return false;
    }

    public void AddSticks(int amount)
    {
        sticks += amount;
    }

    public int GetAmmo() { return ammo; }
    public int GetRawMeat() { return rawMeat; }
    public int GetCookedMeat() { return cookedMeat; }
    public int GetSticks() { return sticks; }
    public int GetFlaskWater() { return flaskWater; }
    public bool HasFlask() { return hasFlask; }
}
