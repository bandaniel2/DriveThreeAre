using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }
    public int currentMoney = 0;

    public static event Action<int> MoneyChanged;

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

    public void GainMoney(int money)
    {
        currentMoney += money;
        MoneyChanged?.Invoke(currentMoney);
    }

    public bool SpendMoney(int money)
    {
        if(currentMoney >= money)
        {
            currentMoney -= money;
            MoneyChanged?.Invoke(currentMoney);
            return true;
        }
        return false;
    }
}
