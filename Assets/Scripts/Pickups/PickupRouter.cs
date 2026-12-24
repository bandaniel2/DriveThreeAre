using System;
using UnityEngine;

public class PickupRouter : MonoBehaviour
{
    private AudioManager audioManager;
    private TimeManager timeManager;
    [SerializeField] private Player player;

    private void OnEnable()
    {
        Pickup.PickupEvent += HandlePickup;
    }

    private void OnDisable()
    {
        Pickup.PickupEvent -= HandlePickup;
    }

    void Awake()
    {
        audioManager = GetComponent<AudioManager>();
        timeManager = GetComponent<TimeManager>();
    }


    public void HandlePickup(Pickup pickup)
    {
        pickup.ApplyEffect(this);
        audioManager.PlaySound(pickup.pickupSound);
    }

    public void AddTime(float seconds)
    {
        timeManager.AddTime(seconds);
    }

    public void DamagePlayer()
    {
        player.TakeDamage();
    }

    public void GainMoney(int money)
    {
        MoneyManager.Instance.GainMoney(money);
    }
}
