using UnityEngine;


public class WeaponController : Entity<WeaponController>
{
    public Animator Anim { get; private set; }
    public SpriteRenderer Sprite { get; private set; }
    public PlayerInputHandler PlayerInputHandler { get; private set; }
    public PlayerStats PlayerStats { get; private set; }
 
    protected override void RegisterStates()
    {
        base.RegisterStates();
        StateMachine.RegisterState(new WeaponIdleState());
        StateMachine.RegisterState(new WeaponAttackState());
    }
    protected override void OnAwake()
    {
        base.OnAwake();
        Anim = GetComponentInChildren<Animator>();
        Sprite = GetComponentInChildren<SpriteRenderer>();
        PlayerInputHandler = GetComponentInParent<PlayerInputHandler>();
        PlayerStats = GetComponentInParent<PlayerStats>();
    }
    protected override void OnStart()
    {
        base.OnStart();
        StateMachine.Initialize<WeaponIdleState>();
    }
    protected override void OnUpdate()
    {
        base.OnUpdate();
    }
    protected override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }

    
}

