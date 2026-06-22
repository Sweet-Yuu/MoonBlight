using UnityEngine;

public class StaticDamageBot : MonoBehaviour,IDamageable
{
    [Header("Bot Settings")]
    [SerializeField] private int damage = 15;
    [SerializeField] private float damageRadius = 3f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private LayerMask playerLayer;
    public int currentHealth = 100;
    
    private float cooldownTimer;

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        //if (cooldownTimer >= attackCooldown)
        //{
        //    TryAttackPlayer();
        //}
    }

    //private void TryAttackPlayer()
    //{
    //    // Quét tia tròn xung quanh vị trí của Bot xem có Player không
    //    Collider2D playerCollider = Physics2D.OverlapCircle(transform.position, damageRadius, playerLayer);

    //    if (playerCollider != null)
    //    {
    //        // Lấy PlayerController thông qua Collider quét được
    //        PlayerController player = playerCollider.GetComponent<PlayerController>();

    //        if (player != null)
    //        {
    //            // Thò tay vào kho lấy PlayerHealth và gọi hàm TakeDamage truyền vào (Sát thương, Vị trí của Bot)
    //            player.GetFeature<PlayerHealth>()?.TakeDamage(damage, transform.position);

    //            // Reset lại thời gian hồi chiêu
    //            cooldownTimer = 0f;

               
    //        }
    //    }
    //}

    // Vẽ một vòng tròn đỏ trong Scene để bạn dễ căn chỉnh tầm đánh của Bot
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, damageRadius);
    }

    
    private void Die() => Destroy(gameObject);

    public void TakeDamaged(PlayerStats attackerStats)
    {
        if (attackerStats == null) return;


        var attackResult = attackerStats.GetAttackDamageResult();
        int rawDamage = attackResult.finalDamage;
        bool isCrit = attackResult.isCrit;

        int finalDamage = rawDamage;

        currentHealth -= finalDamage;


        if (isCrit)
        {
            Debug.Log($"<color=yellow>Crit!</color> Get {finalDamage} damage by player");
        }
        else
        {
            Debug.Log($"Get {finalDamage} damage");
        }

        if (currentHealth <= 0) Die();
    }
}