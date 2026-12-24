using UnityEngine;

public class PlusTimePickup : Pickup
{
    [HideInInspector] public float bonusTime;
    [SerializeField] private float startSpacing = 120f;
    [SerializeField] private float spacingGap = 20f;

    public override float StartSpacing => startSpacing;
    public override float SpacingGap => spacingGap;
    public override void ApplyEffect(PickupRouter router)
    {
        router.AddTime(bonusTime);
    }
}
