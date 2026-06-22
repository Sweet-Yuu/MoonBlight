using UnityEngine;

public class WeaponAttackState : State<WeaponController>
{
    private WeaponAttack _attack;
    private bool _isFinished;

    public override void Enter()
    {
        base.Enter();
        _isFinished = false;
        _attack = Owner.GetFeature<WeaponAttack>();
    }

    public override void Update()
    {
        base.Update();
    }

    public void TriggerAttackCollider()
    {
        _attack?.CheckAttackCollider();
    }

    public void FinishAnimation()
    {
        _isFinished = true;
    }

    public bool IsAnimationFinished()
    {
        return _isFinished;
    }
}