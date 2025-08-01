using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _healthPoints;

    public event UnityAction Death;

    public float MaxHealth => _maxHealth;
    public float HealthPoints => _healthPoints;

    public void TakeDamage(float damage)
    {
        if (damage >= 0)
        {
            _healthPoints -= damage;

            if (_healthPoints < 0)
            {
                Death?.Invoke();
            }
        }
    }

    public void RestoreHealth(float healthRecover)
    {
        if (healthRecover >= 0)
        {
            if (_healthPoints + healthRecover > _maxHealth)
            {
                _healthPoints = _maxHealth;
            }
            else
            {
                _healthPoints += healthRecover;
            }
        }
    }
}
