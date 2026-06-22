using UnityEngine;


public class AnimationWeaponBridge : MonoBehaviour
{
    private WeaponController _weapon;

    private void Awake()
    {
        _weapon = GetComponentInParent<WeaponController>();
    }
    public void TriggerEventAttackAnimation()
    {
        if (_weapon == null) return;

        if (_weapon.StateMachine.CurrentState is WeaponAttackState attackState)
        {
            attackState.TriggerAttackCollider();
        }
    }
    public void FinishWeaponAttackAnimation()
    {
        if (_weapon == null) return;

        if (_weapon.StateMachine.CurrentState is WeaponAttackState attackState)
        {
            attackState.FinishAnimation();
        }
    }
}

