using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [SerializeField] private Animator anim;
    [SerializeField] private float delayDieTime = 0.5f; 

    private bool _isDeadState; // Đổi tên biến local để tránh trùng lặp nếu cần

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = maxHealth;
        
        if (anim == null) anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
        _isDeadState = false;

        if (anim != null)
        {
            // Ép tắt trạng thái chết bằng Bool
            anim.SetBool("isDead", false);
            // Ép Animator chạy ngay lập tức clip di chuyển mặc định (Ghi đúng tên clip màu cam trong Animator của bạn)
            anim.Play("Animation fire fly"); 
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isDeadState || damage <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log(gameObject.name + " nhận " + damage + " sát thương. Máu còn: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (_isDeadState) return;

        _isDeadState = true;

        if (anim != null) 
        {
            // Bật trạng thái chết bằng Bool
            anim.SetBool("isDead", true);
        }

        StartCoroutine(WaitAndDisable());
    }

    private IEnumerator WaitAndDisable()
    {
        yield return new WaitForSeconds(delayDieTime);
        gameObject.SetActive(false);
    }
}