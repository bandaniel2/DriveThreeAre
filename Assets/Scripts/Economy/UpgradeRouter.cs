using System;
using UnityEngine;

public class UpgradeRouter : MonoBehaviour
{
    private const string TopSpeed = "Top speed";
    private const string Acceleration = "Acceleration";
    private const string Brakes = "Brakes";
    private const string Shield = "Shield";
    private const string MoreMoney = "More money";
    private const string MaxTime = "Max time";
    private const string MoreBonusTime = "More bonus time";

    [SerializeField] private Car car;
    [SerializeField] private Player player;
    [SerializeField] private PlusTimePickup timePickup;
    private Spawner spawner;
    private TimeManager timeManager;
    public void ApplyUpgrades()
    {
        spawner = GetComponent<Spawner>();
        timeManager = GetComponent<TimeManager>();

        ApplyTopSpeed();
        ApplyAcceleration();
        ApplyBrakes();
        ApplyShield();
        ApplyMoreMoney();
        ApplyMaxTime();
        ApplyMoreBonusTime();
    }

    private void ApplyTopSpeed()
    {
        car.topSpeed = GetValue(TopSpeed);
    }

    private void ApplyAcceleration()
    {
        car.acceleration = GetValue(Acceleration);
    }

    private void ApplyBrakes()
    {
        car.brakes = GetValue(Brakes);
    }

    private void ApplyShield()
    {
        player.lives = (int)GetValue(Shield);
    }

    private void ApplyMoreMoney()
    {
        spawner.iteration = (int)GetValue(MoreMoney);
    }

    private void ApplyMaxTime()
    {
        timeManager.maxTime = GetValue(MaxTime);
    }

    private void ApplyMoreBonusTime()
    {
        timePickup.bonusTime = (int)GetValue(MoreBonusTime);
    }

    private float GetValue(string name)
    {
        return UpgradeManager.Instance.GetCurrentValue(name);
    }
}
