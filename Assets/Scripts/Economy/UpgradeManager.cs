using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    [SerializeField] private List<Upgrade> upgrades;

    public static event Action UpgradePurchased;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public Upgrade GetUpgrade(string name)
    {
        return upgrades.Find(u => u.name == name);
    }

    public int GetNextCost(string name)
    {
        Upgrade upgrade = GetUpgrade(name);
        int nextLevel = upgrade.currentLevel + 1;

        if (nextLevel >= upgrade.levels.Count)
        {
            return -1; 
        }

        return upgrade.levels[nextLevel].cost;
    }

    public float GetCurrentValue(string name)
    {
        Upgrade upgrade = GetUpgrade(name);
        return upgrade.levels[upgrade.currentLevel].value;
    }

    public void BuyUpgrade(string name)
    {
        Upgrade upgrade = GetUpgrade(name);

        int cost = upgrade.levels[upgrade.currentLevel + 1].cost;

        if (MoneyManager.Instance.SpendMoney(cost))
        {
            upgrade.currentLevel++;

            UpgradePurchased?.Invoke();
        }
    }
}
