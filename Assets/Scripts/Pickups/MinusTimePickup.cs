using UnityEngine;

public class MinusTimePickup : Pickup
{
    [SerializeField] private float bonusTime = -5f;
    [SerializeField] private float startSpacing = 350f;
    [SerializeField] private float spacingGap = -10f;

    public override float StartSpacing => startSpacing;
    public override float SpacingGap => spacingGap;
    public override void ApplyEffect(PickupRouter router)
    {
        router.AddTime(bonusTime);
    }
}
