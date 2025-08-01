using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxValue;
    [SerializeField] private float _value;

    public event UnityAction Death;

    public float MaxValue => _maxValue;
    public float Value => _value;

    public void TakeDamage(float damage)
    {
        if (damage >= 0)
        {
            _value -= damage;

            if (_value < 0)
            {
                Death?.Invoke();
            }
        }
    }

    public void RestoreHealth(float healthRecover)
    {
        if (healthRecover >= 0)
        {
            if (_value + healthRecover > _maxValue)
            {
                _value = _maxValue;
            }
            else
            {
                _value += healthRecover;
            }
        }
    }
}
