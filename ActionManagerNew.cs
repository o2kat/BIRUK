using UnityEngine;

public class ActionManagerNew : MonoBehaviour
{
    private string currentActionType = "";
    private bool actionInProgress = false;

    public void DoAction(string actionType)
    {
        if (actionInProgress) return;
        
        var gm = GameManager.Instance;
        if (gm == null || gm.isGameOver) return;

        currentActionType = actionType;
        actionInProgress = true;

        int hoursCost = GetHoursCost(actionType);
        int hoursLeft = 20 - gm.currentHour;

        if (hoursCost > hoursLeft)
        {
            actionInProgress = false;
            NotificationSceneManager.Show("Недостаточно часов!\nОсталось: " + hoursLeft + " часов", "MainGameScene");
            return;
        }

        switch (actionType)
        {
            case "walk":
                gm.MovePlayer(20f, false);
                gm.playerHunger -= 10;
                gm.playerRest -= 5;
                gm.playerThirst -= 10;
                ShowActionResult("Вы идёте вперёд.\n-2 часа", false);
                break;

            case "sneak":
                gm.MovePlayer(10f, false);
                gm.threatDistance += 5f;
                gm.playerHunger -= 8;
                gm.playerRest -= 8;
                gm.playerThirst -= 8;
                ShowActionResult("Вы крадётесь осторожно.\n-3 часа", false);
                break;

            case "run":
                if (gm.playerRest >= 15)
                {
                    gm.MovePlayer(35f, true);
                    gm.playerRest -= 20;
                    gm.playerHunger -= 15;
                    gm.playerThirst -= 15;
                    ShowActionResult("Вы пробежали некоторое расстояние.\n-2 часа", false);
                }
                else
                {
                    NotificationSceneManager.Show("Недостаточно отдыха для бега!", "MainGameScene");
                }
                break;

            case "collectSticks":
                gm.playerHunger -= 5;
                gm.playerThirst -= 5;
                NotificationSceneManager.Show("Вы собрали палки.\n-1 час", "MainGameScene");
                return;

            case "fillFlask":
                gm.playerThirst = Mathf.Min(100f, gm.playerThirst + 50);
                NotificationSceneManager.Show("Вы наполнили флягу.\n+50 жажда\n-1 час", "MainGameScene");
                return;

            case "explore":
                if (Random.value > 0.5f)
                {
                    gm.playerHunger -= 10;
                    gm.playerThirst -= 10;
                    gm.playerRest -= 10;
                    NotificationSceneManager.Show("Вы обыскали местность.\nНичего не найдено.\n-3 часа", "MainGameScene");
                }
                else
                {
                    int roll = Random.Range(0, 100);
                    if (roll < 50)
                    {
                        int ammoFound = Random.Range(3, 8);
                        InventoryManager.Instance.ammo += ammoFound;
                        NotificationSceneManager.Show($"Вы нашли тайник!\n{ammoFound} патронов.\n-3 часа", "MainGameScene");
                    }
                    else if (roll < 80)
                    {
                        InventoryManager.Instance.AddSticks(Random.Range(2, 5));
                        NotificationSceneManager.Show($"Вы нашли палки.\n-3 часа", "MainGameScene");
                    }
                    else
                    {
                        if (!InventoryManager.Instance.HasFlask())
                        {
                            InventoryManager.Instance.AddItem("Фляга");
                            NotificationSceneManager.Show($"Вы нашли флягу!\n-3 часа", "MainGameScene");
                        }
                        else
                        {
                            InventoryManager.Instance.flaskWater += 2;
                            NotificationSceneManager.Show($"Вы нашли воду.\n-3 часа", "MainGameScene");
                        }
                    }
                }
                return;

            case "hunt":
                if (gm.playerRest >= 20)
                {
                    gm.playerRest -= 20;
                    gm.playerThirst -= 15;
                    if (Random.value > 0.3f)
                    {
                        InventoryManager.Instance.AddItem("Сырое мясо");
                        NotificationSceneManager.Show("Охота удалась.\nПолучено: Сырое мясо\n-4 часа", "MainGameScene");
                    }
                    else
                    {
                        NotificationSceneManager.Show("Охота не удалась.\n-4 часа", "MainGameScene");
                    }
                }
                else
                {
                    NotificationSceneManager.Show("Слишком устал для охоты.", "MainGameScene");
                }
                return;

            case "fire":
                gm.playerHunger -= 10;
                gm.playerRest -= 5;
                gm.playerThirst -= 5;
                gm.playerHealth = Mathf.Min(100f, gm.playerHealth + 15);
                gm.threatDistance += 15f;
                ShowActionResult("Вы развели костёр.\n+15 здоровье\n-2 часа", false);
                break;

            case "cookFood":
                if (InventoryManager.Instance.GetRawMeat() > 0)
                {
                    gm.playerHunger -= 5;
                    gm.playerRest -= 3;
                    gm.playerThirst -= 3;
                    InventoryManager.Instance.UseRawMeatOnFire();
                    NotificationSceneManager.Show("Вы пожарили мясо.\nПолучено: Еда\n-2 часа", "MainGameScene");
                }
                else
                {
                    NotificationSceneManager.Show("Нет сырого мяса!\n-2 часа", "MainGameScene");
                }
                return;

            case "rest":
                gm.playerHunger -= 15;
                gm.playerThirst -= 10;
                gm.playerRest = Mathf.Min(100f, gm.playerRest + 40);
                gm.playerHealth = Mathf.Min(100f, gm.playerHealth + 10);
                ShowActionResult("Вы отдохнули.\n+40 отдых\n+10 здоровье\n-4 часа", false);
                break;

            case "endDay":
                gm.currentHour = 8;
                gm.currentDay++;
                gm.threatDistance -= 20f;
                gm.playerRest = Mathf.Min(100f, gm.playerRest + 20);
                NotificationSceneManager.Show("Новый день.\nОхотники приблизились.", "MainGameScene");
                return;
        }

        ProcessStats(gm);
    }

    void ShowActionResult(string message, bool isAmbush)
    {
        var gm = GameManager.Instance;

        if (gm.playerHunger <= 0 || gm.playerThirst <= 0 || gm.playerRest <= 0)
        {
            ProcessStats(gm);
            return;
        }

        gm.AdvanceTime(GetHoursCost(currentActionType));

        if (gm.CheckAmbush())
        {
            NotificationSceneManager.Show("ЗАСАДА!", "ShootoutScene");
        }
        else if (gm.CheckWin())
        {
            NotificationSceneManager.Show("ПОБЕДА!\nВы сбежали!", "WinScene");
        }
        else
        {
            NotificationSceneManager.Show(message, "MainGameScene");
        }
    }

    void ProcessStats(GameManager gm)
    {
        bool showNotification = false;
        string notification = "";

        if (gm.playerHunger <= 0)
        {
            gm.playerHunger = 0;
            gm.playerHealth -= 20;
            gm.playerHealth = Mathf.Max(0, gm.playerHealth);
            notification += "Вы голодны.\n-20 здоровья\n";
            showNotification = true;
        }
        if (gm.playerThirst <= 0)
        {
            gm.playerThirst = 0;
            gm.playerHealth -= 25;
            gm.playerHealth = Mathf.Max(0, gm.playerHealth);
            notification += "Вы мучаетесь от жажды.\n-25 здоровья\n";
            showNotification = true;
        }
        if (gm.playerRest <= 0)
        {
            gm.playerRest = 0;
            gm.playerHealth -= 10;
            gm.playerHealth = Mathf.Max(0, gm.playerHealth);
            notification += "Вы очень устали.\n-10 здоровья\n";
            showNotification = true;
        }

        if (gm.playerHealth <= 0)
        {
            gm.isGameOver = true;
            NotificationSceneManager.Show("Вы погибли.", "GameOverScene");
            return;
        }

        if (showNotification)
        {
            NotificationSceneManager.Show(notification.TrimEnd('\n'), "MainGameScene");
        }
        else
        {
            int hours = GetHoursCost(currentActionType);
            NotificationSceneManager.Show($"{GetActionName(currentActionType)}\n-{hours} часов", "MainGameScene");
        }
    }

    public void ResetActionState()
    {
        actionInProgress = false;
        currentActionType = "";
    }

    string GetActionName(string action)
    {
        switch (action)
        {
            case "walk": return "Вы идёте вперёд";
            case "sneak": return "Вы крадётесь осторожно";
            case "run": return "Вы пробежали некоторое расстояние";
            case "fire": return "Вы развели костёр";
            case "rest": return "Вы отдохнули";
            case "collectSticks": return "Вы собрали палки";
            case "fillFlask": return "Вы наполнили флягу";
            case "explore": return "Вы исследуете местность";
            case "hunt": return "Вы охотитесь";
            case "cookFood": return "Вы готовите еду";
            default: return action;
        }
    }

    int GetHoursCost(string action)
    {
        switch (action)
        {
            case "walk": return 2;
            case "sneak": return 3;
            case "run": return 2;
            case "collectSticks": return 1;
            case "fillFlask": return 1;
            case "explore": return 3;
            case "hunt": return 4;
            case "fire": return 2;
            case "cookFood": return 2;
            case "rest": return 4;
            case "endDay": return 0;
            default: return 0;
        }
    }
}
