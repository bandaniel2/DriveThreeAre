using UnityEngine;

public class MoneyPickup : Pickup
{
    [SerializeField] private float startSpacing;
    [SerializeField] private float spacingGap;
    [SerializeField] public float startSpawn;
    [SerializeField] public float peak;
    [SerializeField] public float endSpacing = 500f;

    [SerializeField] public int value;

    public override float StartSpacing => startSpacing;
    public override float SpacingGap => spacingGap;
    public override void ApplyEffect(PickupRouter router)
    {
        router.GainMoney(value);
    }
}
