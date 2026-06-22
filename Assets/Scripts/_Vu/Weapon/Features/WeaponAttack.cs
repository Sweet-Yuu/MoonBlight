using UnityEngine;

public class WeaponAttack : FeatureBase<WeaponController>
{
    [Header("Combo Hitboxes")]
    [SerializeField] private WeaponHitbox[] comboHitboxes;

    [Header("Combo Settings")]
    [SerializeField] private float comboResetTime = 0.8f;
    [SerializeField] private int comboMax = 3;

    private int _comboIndex = 0;
    private float _lastAttackTime;
    private int _activeHitboxIndex = -1;

    public int ComboIndex => _comboIndex;

    public override void InitializeFeature(WeaponController owner)
    {
        base.InitializeFeature(owner);

        if (comboHitboxes != null)
        {
            foreach (var hitbox in comboHitboxes)
            {
                if (hitbox != null)
                {
                    hitbox.Initialize(Owner);
                }
            }
        }
    }

    public void HandleComboLogic()
    {
        if (Time.time - _lastAttackTime > comboResetTime)
        {
            _comboIndex = 0;
        }

        _comboIndex++;
        if (_comboIndex > comboMax)
        {
            _comboIndex = 1;
        }

        _activeHitboxIndex = _comboIndex - 1;
        _lastAttackTime = Time.time;
    }

    public void CheckAttackCollider()
    {
        if (comboHitboxes == null || comboHitboxes.Length == 0) return;

        if (_activeHitboxIndex >= 0 && _activeHitboxIndex < comboHitboxes.Length)
        {
            if (comboHitboxes[_activeHitboxIndex] != null)
            {
                comboHitboxes[_activeHitboxIndex].EnableHitbox();
            }
        }
    }

    public void StopAllAttackColliders()
    {
        if (comboHitboxes == null) return;

        foreach (var hitbox in comboHitboxes)
        {
            if (hitbox != null)
            {
                hitbox.DisableHitbox();
            }
        }

        _activeHitboxIndex = -1;
    }
}