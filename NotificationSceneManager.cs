using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class NotificationSceneManager : MonoBehaviour
{
    public static NotificationSceneManager Instance { get; private set; }

    public Text messageText;

    public static string nextScene = "";
    public static List<string> messageQueue = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (messageText == null)
        {
            Debug.LogError("MessageText не назначен в NotificationScene!");
            return;
        }
        
        ShowNextMessage();
    }

    void ShowNextMessage()
    {
        if (messageQueue.Count > 0)
        {
            string msg = messageQueue[0];
            messageQueue.RemoveAt(0);
            messageText.text = msg;
        }
        else
        {
            ActionManagerNew actionManager = FindFirstObjectByType<ActionManagerNew>();
            if (actionManager != null)
            {
                actionManager.ResetActionState();
            }

            if (!string.IsNullOrEmpty(nextScene))
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                SceneManager.LoadScene("MainGameScene");
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            ShowNextMessage();
        }
    }

    public static void Show(string msg, string sceneToLoad)
    {
        messageQueue.Clear();
        messageQueue.Add(msg);
        nextScene = sceneToLoad;
        SceneManager.LoadScene("NotificationScene");
    }

    public static void ShowMultiple(List<string> messages, string sceneToLoad)
    {
        messageQueue = new List<string>(messages);
        nextScene = sceneToLoad;
        SceneManager.LoadScene("NotificationScene");
    }

    public static void Show(string[] messages, string sceneToLoad)
    {
        messageQueue = new List<string>(messages);
        nextScene = sceneToLoad;
        SceneManager.LoadScene("NotificationScene");
    }
}
