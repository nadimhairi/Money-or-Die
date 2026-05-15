using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Player State")]
    public int health = 100;
    public int currentMoney = 0;
    public int currentDay = 1;
    public int totalMoney = 0;

    [Header("KPI Settings")]
    public int baseKPI = 200;
    public int successKPIIncrease = 200;
    public int failureMultiplier = 2;
    public int maxFailureMultiplier = 3;

    [Header("Day Timer Settings")]
    public float dayLengthSeconds = 300f;
    public int startHour = 10;
    public int endHour = 22;

    [Header("UI References")]
    public TextMeshProUGUI dayText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI kpiText;
    public TextMeshProUGUI healthText;
    public GameObject gameOverOverlay;
    public TextMeshProUGUI gameOverDayText;
    public TextMeshProUGUI gameOverMoneyText;

    [HideInInspector]
    public int currentKPI = 200;
    [HideInInspector]
    public bool isGameOver = false;
    [HideInInspector]
    public bool reachCurrentKPI = false;
    [HideInInspector]
    public int consecutiveDayFailures = 0;
    [HideInInspector]
    public float dayTimer = 0f;
    private int lastDisplayedMinutes = -1;

    void Start()
    {
        ResetForNewDay();
        if (gameOverOverlay)
            gameOverOverlay.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (health <= 0 && !isGameOver)
        {
            isGameOver = true;
            UpdateUI();
            return;
        }

        if (isGameOver)
        {
            Time.timeScale = 0f;
            int survivedDays = Mathf.Max(0, currentDay - 1);
            if (gameOverDayText)
                gameOverDayText.text = $"You survived {survivedDays} days";
            if (gameOverMoneyText)
                gameOverMoneyText.text = $"Total Sales: RM{totalMoney}";
            if (gameOverOverlay)
                gameOverOverlay.SetActive(true);
            return;
        }

        dayTimer += Time.deltaTime;

        UpdateTimeTextIfNeeded();

        if (!reachCurrentKPI && currentMoney >= currentKPI)
        {
            reachCurrentKPI = true;
            UpdateUI();
        }

        if (dayTimer >= dayLengthSeconds)
        {
            EndDay();
        }
    }

    public void EndDay()
    {
        if (isGameOver)
            return;

        bool success = reachCurrentKPI || currentMoney >= currentKPI;
        AdvanceDay(success);
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        totalMoney += amount;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UpdateUI();
    }

    private void AdvanceDay(bool success)
    {
        currentDay++;

        if (success)
        {
            consecutiveDayFailures = 0;
            currentKPI += successKPIIncrease;
        }
        else
        {
            consecutiveDayFailures++;
            int multiplier = consecutiveDayFailures == 1 ? failureMultiplier : maxFailureMultiplier;
            currentKPI = Mathf.Max(baseKPI, currentKPI * multiplier);
        }

        ResetForNewDay();
    }

    private void ResetForNewDay()
    {
        currentMoney = 0;
        reachCurrentKPI = false;
        dayTimer = 0f;
        currentKPI = Mathf.Max(baseKPI, currentKPI);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (dayText)
            dayText.text = $"DAY {currentDay}";

        if (timeText)
            timeText.text = GetCurrentTimeString();

        if (moneyText)
            moneyText.text = $"RM{currentMoney}";

        if (kpiText)
            kpiText.text = $"KPI: RM{currentKPI}";

        if (healthText)
            healthText.text = $"{health}HP";
    }

    private void UpdateTimeTextIfNeeded()
    {
        if (!timeText)
            return;

        float normalized = Mathf.Clamp01(dayTimer / dayLengthSeconds);
        float totalHours = Mathf.Lerp(startHour, endHour, normalized);
        int totalMinutes = Mathf.FloorToInt(totalHours * 60f);
        int roundedMinutes = (totalMinutes / 30) * 30;

        if (roundedMinutes == lastDisplayedMinutes)
            return;

        lastDisplayedMinutes = roundedMinutes;
        int hour = roundedMinutes / 60;
        int minute = roundedMinutes % 60;
        timeText.text = $"{hour:00}:{minute:00}";
    }

    private string GetCurrentTimeString()
    {
        float normalized = Mathf.Clamp01(dayTimer / dayLengthSeconds);
        float totalHours = Mathf.Lerp(startHour, endHour, normalized);
        int totalMinutes = Mathf.FloorToInt(totalHours * 60f);
        int roundedMinutes = (totalMinutes / 30) * 30;
        int hour = roundedMinutes / 60;
        int minute = roundedMinutes % 60;
        return $"{hour:00}:{minute:00}";
    }
}
