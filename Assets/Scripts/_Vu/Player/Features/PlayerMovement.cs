using UnityEngine;

public class PlayerMovement : FeatureBase<PlayerController>
{
    private Vector2 targetDirection;
    private float targetSpeed;

    public void SetMovement(Vector2 direction, float speed)
    {
        targetDirection = direction;
        targetSpeed = speed;
    }

    public override void FixedUpdateFeature()
    {
        base.FixedUpdateFeature();
        
        Owner.Rb.linearVelocity = targetDirection * targetSpeed;
    }
}