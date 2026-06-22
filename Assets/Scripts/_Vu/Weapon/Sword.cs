using UnityEngine;

public class Sword : MonoBehaviour
{
    private Collider swordCollider;
    private Animator swordAnim;
    [SerializeField] private int damage = 10;

    private void Awake()
    {
        swordCollider = GetComponent<Collider>();
        swordAnim = GetComponentInChildren<Animator>();
        ToggleWeaponCollider(false);
    }

    public void PlayAttackAnimation(int comboIndex, float crossFadeTime)
    {
        if (swordAnim != null)
        {
            swordAnim.CrossFade($"Sword_Attack{comboIndex}", crossFadeTime);
        }
    }

    public void PlayIdleAnimation(float crossFadeTime)
    {
        if (swordAnim != null)
        {
            swordAnim.CrossFade("Sword_Idle", crossFadeTime);
        }
    }

    public void ToggleWeaponCollider(bool enable)
    {
        if (swordCollider != null)
            swordCollider.enabled = enable;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log($"Hit: {other.name} - Damage: {damage}");
        }
    }
}