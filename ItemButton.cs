using UnityEngine;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    public string itemName;
    public Button button;
    public Text buttonText;
    public Image buttonImage;

    private Color normalColor = Color.white;
    private Color selectedColor = Color.green;

    void Start()
    {
        if (button == null)
            button = GetComponent<Button>();
        
        if (buttonText == null)
            buttonText = GetComponentInChildren<Text>();

        if (buttonText != null)
            buttonText.text = itemName;

        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        ItemSelectionManager.Instance.ToggleItem(itemName);
        UpdateButtonState();
    }

    public void UpdateButtonState()
    {
        if (ItemSelectionManager.Instance.selectedItems.Contains(itemName))
        {
            if (buttonImage != null)
                buttonImage.color = selectedColor;
        }
        else
        {
            if (buttonImage != null)
                buttonImage.color = normalColor;
        }
    }
}
