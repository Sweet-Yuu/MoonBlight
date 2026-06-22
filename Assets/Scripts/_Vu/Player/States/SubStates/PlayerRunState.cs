using UnityEngine;

public class PlayerRunState : State<PlayerController>
{
    private PlayerMovement movementFeature;
    private PlayerStats statsFeature;
    private SpriteRenderer playerSprite; 

    public override void Enter()
    {
        base.Enter();
        movementFeature = Owner.GetFeature<PlayerMovement>();
        statsFeature = Owner.GetFeature<PlayerStats>();

        
        playerSprite = Owner.GetComponentInChildren<SpriteRenderer>();

        if (movementFeature == null) return;
        Owner.Anim.CrossFadeInFixedTime("Run", 0.1f);
    }

    public override void Update()
    {
        if (movementFeature == null) return;
        base.Update();

        if (Owner.PlayerInputHandler.AttackTriggered)
        {
            StateMachine.ChangeState<PlayerAttackState>();
            return;
        }

        Vector2 input = Owner.PlayerInputHandler.MoveInput;
        if (input == Vector2.zero)
        {
            StateMachine.ChangeState<PlayerIdleState>();
            return;
        }

        float moveSpeed = statsFeature != null ? statsFeature.MaxMoveSpeed : 5f;
        movementFeature.SetMovement(input, moveSpeed);
    }

    public override void FixedUpdate()
    {
        if (movementFeature == null) return;
        base.FixedUpdate();
        CheckIfShouldFlip();
    }

    private void CheckIfShouldFlip()
    {
        if (Owner.PlayerInputHandler == null || playerSprite == null) return;

        float moveInputX = Owner.PlayerInputHandler.MoveInput.x;
        if (moveInputX != 0)
        {
          
            playerSprite.flipX = (moveInputX > 0);

           
            Owner.IsFacingRight = (moveInputX < 0);
        }
    }
}