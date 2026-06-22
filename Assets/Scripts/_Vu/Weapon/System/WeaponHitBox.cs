using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    private Collider2D _collider;
    private WeaponController _weapon;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        
        if (_collider != null) _collider.enabled = false;
    }

    
    public void Initialize(WeaponController weapon)
    {
        _weapon = weapon;
    }

   
    public void EnableHitbox()
    {
        if (_collider != null) _collider.enabled = true;
    }

   
    public void DisableHitbox()
    {
        if (_collider != null) _collider.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (_weapon == null) return;

        
        if (col.TryGetComponent(out IDamageable damageable))
        {
            
            damageable.TakeDamaged(_weapon.PlayerStats);

           
            if (col.TryGetComponent(out Rigidbody2D rb))
            {
                Vector2 pushDir = _weapon.PlayerInputHandler.AttackDirection.normalized;
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(pushDir * 5f, ForceMode2D.Impulse);
            }
        }
    }
}