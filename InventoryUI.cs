using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("Панель инвентаря")]
    public GameObject inventoryPanel;
    public TextMeshProUGUI inventoryText;
    public Transform itemListContainer;
    public GameObject itemButtonPrefab;

    [Header("Скрываемые элементы")]
    public GameObject actionPanelToHide;
    public GameObject statsPanelToHide;
    public GameObject extraPanelToHide;

    [Header("Кнопки действий")]
    public Button useButton;
    public Button closeButton;
    public TextMeshProUGUI selectedItemText;

    private List<string> availableItems = new List<string>();
    private string selectedItem = "";

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        CloseInventory();
    }

    void Start()
    {
        CloseInventory();

        if (closeButton)
            closeButton.onClick.AddListener(CloseInventory);
        if (useButton)
            useButton.onClick.AddListener(UseSelectedItem);
    }

    public void ShowInventory()
    {
        if (actionPanelToHide) actionPanelToHide.SetActive(false);
        if (statsPanelToHide) statsPanelToHide.SetActive(false);
        if (extraPanelToHide) extraPanelToHide.SetActive(false);

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(true);
            UpdateInventoryList();
        }
    }

    public void CloseInventory()
    {
        if (inventoryPanel)
            inventoryPanel.SetActive(false);
        
        if (actionPanelToHide) actionPanelToHide.SetActive(true);
        if (statsPanelToHide) statsPanelToHide.SetActive(true);
        if (extraPanelToHide) extraPanelToHide.SetActive(true);
    }

    public void UpdateInventoryList()
    {
        availableItems.Clear();

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager.Instance = null!");
            return;
        }

        int ammo = InventoryManager.Instance.GetAmmo();
        if (ammo > 0) availableItems.Add($"Патроны x{ammo}");

        int sticks = InventoryManager.Instance.GetSticks();
        if (sticks > 0) availableItems.Add($"Палки x{sticks}");

        if (InventoryManager.Instance.HasFlask())
        {
            int water = InventoryManager.Instance.GetFlaskWater();
            availableItems.Add($"Фляга (вода x{water})");
        }

        int rawMeat = InventoryManager.Instance.GetRawMeat();
        if (rawMeat > 0) availableItems.Add($"Сырое мясо x{rawMeat}");

        int cookedMeat = InventoryManager.Instance.GetCookedMeat();
        if (cookedMeat > 0) availableItems.Add($"Готовая еда x{cookedMeat}");

        foreach (string item in GameManager.Instance.selectedItems)
        {
            if (!availableItems.Contains(item))
                availableItems.Add(item);
        }

        RebuildItemButtons();

        string text = "ИНВЕНТАРЬ\n\n";
        text += $"Патроны: {ammo}\n";
        text += $"Палки: {sticks}\n";

        if (InventoryManager.Instance.HasFlask())
        {
            text += $"Фляга: {InventoryManager.Instance.GetFlaskWater()} зарядов\n";
        }

        text += $"\nЕДА:\n";
        text += $"Сырое мясо: {rawMeat}\n";
        text += $"Готовая еда: {cookedMeat}\n";

        if (inventoryText)
            inventoryText.text = text;

        selectedItem = "";
        UpdateSelection();
    }

    void RebuildItemButtons()
    {
        Debug.Log("RebuildItemButtons: container=" + itemListContainer + ", prefab=" + itemButtonPrefab + ", items count=" + availableItems.Count);
        
        if (itemListContainer == null || itemButtonPrefab == null) 
        {
            Debug.LogError("Container or prefab missing!");
            return;
        }

        foreach (Transform child in itemListContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (string item in availableItems)
        {
            GameObject btn = Instantiate(itemButtonPrefab, itemListContainer);
            
            TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText == null)
            {
                Text legacyText = btn.GetComponentInChildren<Text>();
                if (legacyText != null) legacyText.text = item;
            }
            else
            {
                btnText.text = item;
            }

            Button button = btn.GetComponent<Button>();
            if (button)
            {
                string capturedItem = item;
                button.onClick.AddListener(() => OnItemClicked(capturedItem));
            }
        }
    }

    void OnItemClicked(string item)
    {
        selectedItem = item;
        UpdateSelection();
    }

    void UpdateSelection()
    {
        if (selectedItemText)
        {
            if (string.IsNullOrEmpty(selectedItem))
                selectedItemText.text = "Выберите предмет";
            else
                selectedItemText.text = selectedItem;
        }

        if (useButton)
        {
            bool canUse = false;
            if (selectedItem.Contains("Фляга")) canUse = true;
            if (selectedItem.Contains("Готовая еда")) canUse = true;
            if (selectedItem.Contains("Аптечка")) canUse = true;
            if (selectedItem.Contains("Бинты")) canUse = true;
            
            useButton.interactable = canUse;
        }
    }

    void UseSelectedItem()
    {
        if (string.IsNullOrEmpty(selectedItem)) return;

        bool used = false;

        if (selectedItem.Contains("Фляга"))
        {
            if (InventoryManager.Instance.UseFlask())
            {
                NotificationSceneManager.Show("Вы выпили воды.\n+40 жажда", "MainGameScene");
                used = true;
            }
        }
        else if (selectedItem.Contains("Готовая еда") || selectedItem.Contains("Еда x"))
        {
            if (InventoryManager.Instance.EatFood())
            {
                NotificationSceneManager.Show("Вы съели еду.\n+30 голод", "MainGameScene");
                used = true;
            }
        }
        else if (selectedItem.Contains("Аптечка"))
        {
            GameManager.Instance.playerHealth = Mathf.Min(100f, GameManager.Instance.playerHealth + 30);
            NotificationSceneManager.Show("Вы использовали аптечку.\n+30 здоровье", "MainGameScene");
            used = true;
        }
        else if (selectedItem.Contains("Бинты"))
        {
            GameManager.Instance.playerHealth = Mathf.Min(100f, GameManager.Instance.playerHealth + 15);
            NotificationSceneManager.Show("Вы перевязали раны.\n+15 здоровье", "MainGameScene");
            used = true;
        }
        else
        {
            NotificationSceneManager.Show("Этот предмет\nнельзя использовать.", "MainGameScene");
        }

        if (used)
        {
            CloseInventory();
        }
    }
}
