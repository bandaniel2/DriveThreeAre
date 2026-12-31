using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button menuButton;

    [SerializeField] private Image[] shieldIcons;

    [SerializeField] private float SpeedStartAngle = 94;
    [SerializeField] private float SpeedRotation = -2;
    [SerializeField] private RectTransform speedIcon;
    [SerializeField] private TextMeshProUGUI speedText;

    [SerializeField] private float distance = 0;

    void Awake()
    {
        UpdateMoneyDisplay(MoneyManager.Instance.currentMoney);
    }

    private void OnEnable() 
    {
        TimeManager.TimeUpdated += UpdateTimeDisplay;
        MoneyManager.MoneyChanged += UpdateMoneyDisplay;
        TimeManager.GameOver += GameOverScreen;
        Player.PlayerDamaged += UpdateShieldDisplay;
        Car.SpeedChanged += UpdateSpeedDisplay;
        Car.DistanceChanged += UpdateDistance;
    }

    private void OnDisable() 
    {
        TimeManager.TimeUpdated -= UpdateTimeDisplay; 
        MoneyManager.MoneyChanged -= UpdateMoneyDisplay;
        TimeManager.GameOver -= GameOverScreen;
        Player.PlayerDamaged -= UpdateShieldDisplay;
        Car.SpeedChanged -= UpdateSpeedDisplay;
        Car.DistanceChanged -= UpdateDistance;
    }

    public void UpdateShieldDisplay(int currentShields)
    {
        for (int i = 0; i < shieldIcons.Length; i++)
        {
            if (shieldIcons[i] != null)
            {
                shieldIcons[i].gameObject.SetActive(i < currentShields - 1);
            }
        }
    }

    void UpdateDistance(float dist)
    {
        distance = dist;
    }

    void UpdateTimeDisplay(float time)
    {
        counterText.text = time.ToString("F2");
    }
    void UpdateMoneyDisplay(int money)
    {
        moneyText.text = money.ToString() + "$";
    }
    void UpdateSpeedDisplay(float speed)
    {
        speed = Mathf.Abs(speed);
        float targetAngle = SpeedStartAngle + (speed * SpeedRotation);
        speedIcon.transform.localRotation = Quaternion.Euler(0f, 0f, targetAngle);

        speedText.text = speed.ToString("F1");
    }

    void GameOverScreen(float score)
    {
        gameOverText.text = $"Game Over!\nYou traveled {distance:F0} meters";
        shopButton.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(true);
        menuButton.gameObject.SetActive(true);
    }
}
