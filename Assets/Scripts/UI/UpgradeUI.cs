using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [SerializeField] private string upgradeName; 

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Button buyButton;

    private void OnEnable()
    {
        UpgradeManager.UpgradePurchased += RefreshUI;
        MoneyManager.MoneyChanged += OnMoneyChanged;
    }

    private void OnDisable()
    {
        UpgradeManager.UpgradePurchased -= RefreshUI;
        MoneyManager.MoneyChanged -= OnMoneyChanged;
    }

    private void Start()
    {
        RefreshUI();
    }

    public void BuyUpgrade()
    {
        UpgradeManager.Instance.BuyUpgrade(upgradeName);
    }

    private void OnMoneyChanged(int _)
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        var upgrade = UpgradeManager.Instance.GetUpgrade(upgradeName);
        int maxLevel = upgrade.levels.Count - 1;
        titleText.text = upgrade.name;
        levelText.text = $"Lvl {upgrade.currentLevel} / {maxLevel}";

        int cost = UpgradeManager.Instance.GetNextCost(upgradeName);

        if (cost == -1)
        {
            costText.text = "MAXED";
            buyButton.interactable = false;
        }
        else
        {
            costText.text = $"{cost}$";
            buyButton.interactable = MoneyManager.Instance.currentMoney >= cost;
        }
    }
}
