using UnityEngine;

public class Health
{
    private readonly float _minHealth;
    private readonly float _maxHealth;

    private float _currentHealth;

    public bool IsDead => _currentHealth <= 0f;
    public float CurrentHealth => _currentHealth;

    public Health(float minHealth, float maxHealth)
    {
        _minHealth = minHealth;
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, out float targetHp)
    {
        targetHp = _currentHealth;
        if (_currentHealth <= damage)
        {
            _currentHealth = 0f;
            targetHp = 0f;
        }
        else
        {
            _currentHealth -= damage;
        }
        Debug.Log($"Текущее здоровье: {_currentHealth}");
    }
}