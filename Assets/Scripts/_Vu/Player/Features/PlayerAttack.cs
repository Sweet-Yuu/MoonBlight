using System;
using UnityEngine;

public class PlayerAttack : ObserverBase<PlayerController>
{
    public event Action<int> OnAttack;
    public event Action OnResetAttack;

    public int maxCombo = 2;
    private int currentCombo = 0;

    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float attackDuration = 0.25f;
    [SerializeField] private float comboResetWindow = 0.8f;

    private float lastAttackTime;
    private bool isAttacking = false;

    private bool hasBufferAttack = false;
    private float bufferTimeCounter = 0f;
    [SerializeField] private float inputBufferWindow = 0.2f;

    [SerializeField] private float thrustForce = 2f;

    private Sword playerSword;
    private PlayerMovement movementFeature; 

    public override void InitializeFeature(PlayerController owner)
    {
        base.InitializeFeature(owner);
        playerSword = Owner.GetComponentInChildren<Sword>();
        movementFeature = Owner.GetFeature<PlayerMovement>(); 
    }

    protected override void OnUpdateObserver()
    {
        if (hasBufferAttack)
        {
            bufferTimeCounter -= Time.deltaTime;
            if (bufferTimeCounter <= 0) hasBufferAttack = false;
        }

        if (isAttacking && Time.time >= lastAttackTime + attackDuration)
        {
            ResetAttackLogic();
        }

        if (hasBufferAttack && Time.time >= lastAttackTime + attackCooldown)
        {
            hasBufferAttack = false;
            ExecuteCombo();
        }
    }

    public void AttackCombo()
    {
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            ExecuteCombo();
        }
        else
        {
            hasBufferAttack = true;
            bufferTimeCounter = inputBufferWindow;
        }
    }

    private void ExecuteCombo()
    {
        if (Time.time > lastAttackTime + comboResetWindow)
        {
            currentCombo = 0;
        }

        isAttacking = true;
        lastAttackTime = Time.time;

        HandleAttackThrust();

        OnAttack?.Invoke(currentCombo);

        if (playerSword != null)
        {
            playerSword.PlayAttackAnimation(currentCombo, 0.05f);
            CancelInvoke(nameof(TurnOffWeaponCollider));
            playerSword.ToggleWeaponCollider(true);
            Invoke(nameof(TurnOffWeaponCollider), attackDuration * 0.6f);
        }

        currentCombo = (currentCombo < maxCombo) ? currentCombo + 1 : 0;
    }

    private void HandleAttackThrust()
    {
        if (Owner.PlayerInputHandler == null || Owner.Rb == null) return;

        Vector2 thrustDir = Owner.PlayerInputHandler.AttackDirection.normalized;
        if (thrustDir == Vector2.zero)
        {
            thrustDir = Owner.IsFacingRight ? Vector2.right : Vector2.left;
        }

       
        Owner.Rb.linearVelocity = thrustDir * thrustForce;
    }

    private void ResetAttackLogic()
    {
        if (!isAttacking) return;
        isAttacking = false;

        if (playerSword != null)
        {
            playerSword.PlayIdleAnimation(0.1f);
            playerSword.ToggleWeaponCollider(false);
        }
        OnResetAttack?.Invoke();
    }

    private void TurnOffWeaponCollider()
    {
        if (playerSword != null) playerSword.ToggleWeaponCollider(false);
    }

    private void OnDisable()
    {
        CancelInvoke();
        hasBufferAttack = false;
        isAttacking = false;
    }
}