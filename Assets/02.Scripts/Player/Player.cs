using UnityEngine;

public class Player : MonoBehaviour
{
    public int Health { get; private set; } = 50;
    [SerializeField] private GameObject _playerDeathPrefab;
    [SerializeField] private int _maxHealth = 50;
    // 시작 체력은 최대 체력과 별개다(기존 동작 유지: 시작 50, 회복 아이템으로 최대치까지 회복).
    [SerializeField] private int _startHealth = 50;

    private bool _isDead;

    private void Awake()
    {
        Health = Mathf.Min(_startHealth, _maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
            PlayerDeath();
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance?.PlayPlayerHitSound();
        }
    }

    public void PlayerDeath()
    {
        if (_isDead) return;
        _isDead = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance?.PlayPlayerDeadSound();
        }
        if (_playerDeathPrefab != null)
        {
            Instantiate(_playerDeathPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    public void Heal(int healAmount)
    {
        if (healAmount <= 0) return;

        Health += healAmount;
        if (Health > _maxHealth)
        {
            Health = _maxHealth;
        }
    }

    public int Coin { get; private set; } = 0;

    public void AddCoin(int amount = 1)
    {
        if (amount <= 0) return;
        Coin += amount;
    }

    public bool UseCoin(int amount = 1)
    {
        if (amount <= 0) return false;
        if (Coin >= amount)
        {
            Coin -= amount;
            return true;
        }
        return false;
    }
}