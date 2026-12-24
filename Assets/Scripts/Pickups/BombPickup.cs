using UnityEngine;

public class BombPickup : Pickup
{
    [SerializeField] private float startSpacing = 700f;
    [SerializeField] private float spacingGap = -20f;

    public override float StartSpacing => startSpacing;
    public override float SpacingGap => spacingGap;
    public override void ApplyEffect(PickupRouter router)
    {
        router.DamagePlayer();
    }
}
