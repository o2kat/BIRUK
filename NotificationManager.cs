using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class NotificationManager : MonoBehaviour
{
    public static NotificationManager Instance { get; private set; }

    [Header("Панель оповещения")]
    public GameObject notificationPanel;
    public Text notificationText;
    public Button continueButton;

    [Header("Настройки")]
    public float autoCloseTime = 3f;
    public bool waitForClick = true;

    private bool isShowing = false;
    private System.Action onCompleteCallback;

    void Awake()
    {
        Instance = this;
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    public void ShowNotification(string message, bool waitClick = true, System.Action onComplete = null)
    {
        if (notificationPanel == null || notificationText == null) return;

        isShowing = true;
        onCompleteCallback = onComplete;
        waitForClick = waitClick;

        notificationText.text = message;
        notificationPanel.SetActive(true);

        if (!waitClick)
        {
            StartCoroutine(AutoClose());
        }
    }

    public void OnContinueClick()
    {
        if (!isShowing) return;

        notificationPanel.SetActive(false);
        isShowing = false;

        onCompleteCallback?.Invoke();
        onCompleteCallback = null;
    }

    IEnumerator AutoClose()
    {
        yield return new WaitForSeconds(autoCloseTime);
        OnContinueClick();
    }

    public bool IsShowing()
    {
        return isShowing;
    }
}
