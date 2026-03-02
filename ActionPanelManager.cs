using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ActionPanelManager : MonoBehaviour
{
    [Header("Ссылка на инвентарь")]
    public InventoryUI inventoryUI;

    [Header("Основные кнопки")]
    public Button moveButton;
    public Button forageButton;
    public Button campfireButton;
    public Button restButton;
    public Button inventoryButton;
    public Button endDayButton;

    [Header("Панели")]
    public GameObject mainActionPanel;
    public GameObject movePanel;
    public GameObject foragePanel;
    public GameObject campfirePanel;

    [Header("Кнопки движения")]
    public Button walkButton;
    public Button sneakButton;
    public Button runButton;
    public Button backMoveButton;

    [Header("Кнопки добычи")]
    public Button collectSticksButton;
    public Button fillFlaskButton;
    public Button exploreButton;
    public Button huntButton;
    public Button backForageButton;

    [Header("Кнопки костра")]
    public Button makeFireButton;
    public Button cookFoodButton;
    public Button backCampfireButton;

    void Start()
    {
        if (moveButton) moveButton.onClick.AddListener(() => ShowSubPanel(movePanel));
        if (forageButton) forageButton.onClick.AddListener(() => ShowSubPanel(foragePanel));
        if (campfireButton) campfireButton.onClick.AddListener(() => ShowSubPanel(campfirePanel));
        if (restButton) restButton.onClick.AddListener(() => DoAction("rest"));
        if (inventoryButton) inventoryButton.onClick.AddListener(() => ShowInventory());
        if (endDayButton) endDayButton.onClick.AddListener(() => DoAction("endDay"));

        if (walkButton) walkButton.onClick.AddListener(() => DoAction("walk"));
        if (sneakButton) sneakButton.onClick.AddListener(() => DoAction("sneak"));
        if (runButton) runButton.onClick.AddListener(() => DoAction("run"));
        if (backMoveButton) backMoveButton.onClick.AddListener(() => ShowMainPanel());

        if (collectSticksButton) collectSticksButton.onClick.AddListener(() => DoAction("collectSticks"));
        if (fillFlaskButton) fillFlaskButton.onClick.AddListener(() => DoAction("fillFlask"));
        if (exploreButton) exploreButton.onClick.AddListener(() => DoAction("explore"));
        if (huntButton) huntButton.onClick.AddListener(() => DoAction("hunt"));
        if (backForageButton) backForageButton.onClick.AddListener(() => ShowMainPanel());

        if (makeFireButton) makeFireButton.onClick.AddListener(() => DoAction("fire"));
        if (cookFoodButton) cookFoodButton.onClick.AddListener(() => DoAction("cookFood"));
        if (backCampfireButton) backCampfireButton.onClick.AddListener(() => ShowMainPanel());

        ShowMainPanel();
    }

    void ShowMainPanel()
    {
        if (mainActionPanel) mainActionPanel.SetActive(true);
        if (movePanel) movePanel.SetActive(false);
        if (foragePanel) foragePanel.SetActive(false);
        if (campfirePanel) campfirePanel.SetActive(false);
    }

    void ShowSubPanel(GameObject panel)
    {
        if (mainActionPanel) mainActionPanel.SetActive(false);
        if (movePanel) movePanel.SetActive(false);
        if (foragePanel) foragePanel.SetActive(false);
        if (campfirePanel) campfirePanel.SetActive(false);
        panel.SetActive(true);
    }

    void ShowInventory()
    {
        ShowMainPanel();
        
        Debug.Log("ShowInventory called");
        InventoryUI ui = FindFirstObjectByType<InventoryUI>();
        Debug.Log("Found UI: " + ui);
        
        if (ui != null)
        {
            ui.ShowInventory();
        }
    }

    void DoAction(string actionType)
    {
        ShowMainPanel();
        GetComponent<ActionManagerNew>().DoAction(actionType);
    }
}
