using UnityEngine;
using UnityEngine.UI;

public class ActionManager : MonoBehaviour
{
    public Button walkButton;
    public Button sneakButton;
    public Button runButton;
    public Button restActionButton;
    public Button huntButton;
    public Button makeFireButton;
    public Button endDayButton;

    private bool actionInProgress = false;

    void Start()
    {
        if (walkButton) walkButton.onClick.AddListener(() => DoAction("walk"));
        if (sneakButton) sneakButton.onClick.AddListener(() => DoAction("sneak"));
        if (runButton) runButton.onClick.AddListener(() => DoAction("run"));
        if (restActionButton) restActionButton.onClick.AddListener(() => DoAction("rest"));
        if (huntButton) huntButton.onClick.AddListener(() => DoAction("hunt"));
        if (makeFireButton) makeFireButton.onClick.AddListener(() => DoAction("fire"));
        if (endDayButton) endDayButton.onClick.AddListener(() => DoAction("endDay"));
    }

    void DoAction(string actionType)
    {
        if (actionInProgress) return;

        var gm = GameManager.Instance;
        if (gm.isGameOver) return;

        int hoursCost = GetHoursCost(actionType);
        int hoursLeft = 20 - gm.currentHour;

        if (hoursCost > hoursLeft)
        {
            NotificationSceneManager.Show("Недостаточно часов!\nОсталось: " + hoursLeft + " часов", "MainGameScene");
            return;
        }

        int hoursCostActual = 0;
        float hungerCost = 0;
        float restCost = 0;
        float thirstCost = 0;
        string actionName = "";

        switch (actionType)
        {
            case "walk":
                hoursCostActual = 2;
                hungerCost = 10;
                restCost = 5;
                thirstCost = 10;
                actionName = "Идти";
                gm.MovePlayer(20f, false);
                break;

            case "sneak":
                hoursCostActual = 3;
                hungerCost = 8;
                restCost = 8;
                thirstCost = 8;
                actionName = "Красться";
                gm.MovePlayer(10f, false);
                gm.threatDistance += 5f;
                break;

            case "run":
                hoursCostActual = 2;
                hungerCost = 15;
                restCost = 20;
                thirstCost = 15;
                actionName = "Бежать";
                if (gm.playerRest >= 15)
                {
                    gm.MovePlayer(35f, true);
                    gm.playerRest -= 15;
                }
                else
                {
                    NotificationSceneManager.Show("Недостаточно отдыха для бега!", "MainGameScene");
                    return;
                }
                break;

            case "rest":
                hoursCostActual = 4;
                hungerCost = 15;
                thirstCost = 10;
                actionName = "Отдыхать";
                gm.playerRest = Mathf.Min(100f, gm.playerRest + 40);
                gm.playerHealth = Mathf.Min(100f, gm.playerHealth + 10);
                break;

            case "hunt":
                hoursCostActual = 4;
                restCost = 20;
                thirstCost = 15;
                actionName = "Охотиться";
                if (Random.value > 0.3f)
                {
                    gm.playerHunger = Mathf.Min(100f, gm.playerHunger + 30);
                    NotificationSceneManager.Show("Охота удачна!\n+30 еда", "MainGameScene");
                }
                else
                {
                    NotificationSceneManager.Show("Охота не удалась", "MainGameScene");
                }
                return;

            case "fire":
                hoursCostActual = 2;
                hungerCost = 10;
                restCost = 5;
                thirstCost = 5;
                actionName = "Развести костёр";
                gm.playerHealth = Mathf.Min(100f, gm.playerHealth + 15);
                gm.threatDistance += 15f;
                NotificationSceneManager.Show("Костёр разведён!\n+15 здоровье", "MainGameScene");
                return;

            case "endDay":
                gm.currentHour = 8;
                gm.currentDay++;
                gm.threatDistance -= 20f;
                gm.playerRest = Mathf.Min(100f, gm.playerRest + 20);
                NotificationSceneManager.Show("Новый день!\nОхотники приблизились", "MainGameScene");
                return;
        }

        gm.playerHunger -= hungerCost;
        gm.playerRest -= restCost;
        gm.playerThirst -= thirstCost;

        if (gm.playerHunger <= 0)
        {
            gm.playerHunger = 0;
            gm.playerHealth -= 20;
            if (gm.playerHealth < 0) gm.playerHealth = 0;
            NotificationSceneManager.Show("Голод!\n-20 здоровья", "MainGameScene");
            return;
        }
        if (gm.playerThirst <= 0)
        {
            gm.playerThirst = 0;
            gm.playerHealth -= 25;
            if (gm.playerHealth < 0) gm.playerHealth = 0;
            NotificationSceneManager.Show("Жажда!\n-25 здоровья", "MainGameScene");
            return;
        }
        if (gm.playerRest <= 0)
        {
            gm.playerRest = 0;
            gm.playerHealth -= 10;
            if (gm.playerHealth < 0) gm.playerHealth = 0;
            NotificationSceneManager.Show("Усталость!\n-10 здоровья", "MainGameScene");
            return;
        }

        if (gm.playerHealth <= 0)
        {
            gm.playerHealth = 0;
            gm.isGameOver = true;
            NotificationSceneManager.Show("Вы погибли!", "GameOverScene");
            return;
        }

        gm.AdvanceTime(hoursCostActual);

        if (gm.CheckAmbush())
        {
            NotificationSceneManager.Show("ЗАСАДА!", "ShootoutScene");
        }
        else
        {
            if (gm.CheckWin())
            {
                NotificationSceneManager.Show("ПОБЕДА!\nВы сбежали!", "WinScene");
            }
            else
            {
                NotificationSceneManager.Show($"{actionName}\n-{hoursCostActual} часов", "MainGameScene");
            }
        }
    }

    int GetHoursCost(string actionType)
    {
        switch (actionType)
        {
            case "walk": return 2;
            case "sneak": return 3;
            case "run": return 2;
            case "rest": return 4;
            case "hunt": return 4;
            case "fire": return 2;
            case "endDay": return 0;
            default: return 0;
        }
    }
}
