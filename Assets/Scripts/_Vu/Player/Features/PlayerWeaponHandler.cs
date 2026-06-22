using UnityEngine;

public class PlayerWeaponHandler : FeatureBase<PlayerController>
{
    [SerializeField] private Transform weaponHoldPoint;
    [SerializeField] private Transform reticleVisual;
    [SerializeField] private Transform capsuleCenterPoint;
    [SerializeField] private float capsuleHeight = 2.5f;
    [SerializeField] private float capsuleWidth = 1.2f;

    private Vector2 _lockedAimDir;
    private bool _isAimLocked = false;

    private Vector3 CenterPosition => capsuleCenterPoint != null ? capsuleCenterPoint.position : transform.position;

    public override void UpdateFeature()
    {
        if (Owner.PlayerInputHandler == null) return;

        Vector2 aimDir;

        if (Owner.StateMachine.CurrentState is PlayerAttackState)
        {
            if (!_isAimLocked)
            {
                _lockedAimDir = Owner.PlayerInputHandler.AttackDirection.normalized;
                if (_lockedAimDir == Vector2.zero)
                {
                    _lockedAimDir = Owner.IsFacingRight ? Vector2.right : Vector2.left;
                }
                _isAimLocked = true;
            }
            aimDir = _lockedAimDir;
        }
        else
        {
            _isAimLocked = false;
            aimDir = Owner.PlayerInputHandler.AttackDirection.normalized;
        }

        UpdateWeaponRotationAndFacing(aimDir);
        UpdateReticlePosition(aimDir);
    }

    private float GetCapsuleEdgeDistance(Vector2 aimDir)
    {
        float a = capsuleWidth / 2f;
        float b = capsuleHeight / 2f;
        float angleRad = Mathf.Atan2(aimDir.y, aimDir.x);
        return (a * b) / Mathf.Sqrt((b * Mathf.Cos(angleRad)) * (b * Mathf.Cos(angleRad)) + (a * Mathf.Sin(angleRad)) * (a * Mathf.Sin(angleRad)));
    }

    private void UpdateWeaponRotationAndFacing(Vector2 aimDir)
    {
        if (weaponHoldPoint == null) return;

        float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        float edgeDistance = GetCapsuleEdgeDistance(aimDir);

        weaponHoldPoint.position = CenterPosition + ((Vector3)aimDir * edgeDistance);

        // NGUYÊN BẢN 360 ĐỘ: Chỉ xoay góc, scale giữ nguyên
        weaponHoldPoint.rotation = Quaternion.Euler(0f, 0f, angle);
        weaponHoldPoint.localScale = Vector3.one;
    }

    private void UpdateReticlePosition(Vector2 aimDir)
    {
        if (reticleVisual == null) return;
        float edgeDistance = GetCapsuleEdgeDistance(aimDir);
        reticleVisual.position = CenterPosition + ((Vector3)aimDir * edgeDistance);
        reticleVisual.right = aimDir;
    }

    public void EquipWeapon(WeaponController newWeapon)
    {
        if (weaponHoldPoint == null || newWeapon == null) return;
        newWeapon.transform.SetParent(weaponHoldPoint);
        newWeapon.transform.localPosition = Vector3.zero;
        newWeapon.transform.localRotation = Quaternion.identity;
        newWeapon.transform.localScale = Vector3.one;
        Owner.SetupWeapon(newWeapon);
    }
}