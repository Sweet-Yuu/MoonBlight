using UnityEngine;

public class PlayerIdleState : State<PlayerController>
{
    private PlayerMovement movementFeature;

    public override void Enter()
    {
        base.Enter();
        movementFeature = Owner.GetFeature<PlayerMovement>();

        Owner.Anim.CrossFadeInFixedTime("Idle", 0.1f);
        movementFeature?.SetMovement(Vector2.zero, 0f);
    }

    public override void Update()
    {
        base.Update();

        if (Owner.PlayerInputHandler.AttackTriggered)
        {
            StateMachine.ChangeState<PlayerAttackState>();
            return;
        }

        if (Owner.PlayerInputHandler.MoveInput != Vector2.zero)
        {
            StateMachine.ChangeState<PlayerRunState>();
        }
    }
}