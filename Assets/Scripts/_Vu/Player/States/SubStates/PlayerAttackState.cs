using UnityEngine;

public class PlayerAttackState : State<PlayerController>
{
    private PlayerAttack playerAttackFeature;
    private SpriteRenderer playerSprite;

    public override void Enter()
    {
        base.Enter();
        playerAttackFeature = Owner.GetFeature<PlayerAttack>();
        playerSprite = Owner.GetComponentInChildren<SpriteRenderer>();

        if (playerAttackFeature != null)
        {
            playerAttackFeature.OnAttack += HandleAttackAnimation;
            playerAttackFeature.OnResetAttack += HandleResetAnimation;
        }
    }

    public override void Exit()
    {
        if (playerAttackFeature != null)
        {
            playerAttackFeature.OnAttack -= HandleAttackAnimation;
            playerAttackFeature.OnResetAttack -= HandleResetAnimation;
        }

       
        if (Owner.Rb != null)
        {
            Owner.Rb.linearVelocity = Vector2.zero;
        }

        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Owner.PlayerInputHandler.AttackTriggered)
        {
            Owner.PlayerInputHandler.ConsumeAttack();
            playerAttackFeature.AttackCombo();
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        CheckIfShouldFlip();
    }

    private void CheckIfShouldFlip()
    {
        if (Owner.PlayerInputHandler == null || playerSprite == null) return;

        float aimX = Owner.PlayerInputHandler.AttackDirection.x;
        if (aimX != 0)
        {
            playerSprite.flipX = (aimX < 0);
            Owner.IsFacingRight = (aimX > 0);
        }
    }

    private void HandleAttackAnimation(int comboIndex)
    {
        Owner.Anim.CrossFade($"Attack{comboIndex}", 0.05f);
    }

    private void HandleResetAnimation()
    {
        
        if (Owner.Rb != null)
        {
            Owner.Rb.linearVelocity = Vector2.zero;
        }

        Owner.Anim.CrossFade("Idle", 0.1f);

        
        if (Owner.PlayerInputHandler.MoveInput != Vector2.zero)
        {
            StateMachine.ChangeState<PlayerRunState>();
        }
        else
        {
            StateMachine.ChangeState<PlayerIdleState>();
        }
    }
}