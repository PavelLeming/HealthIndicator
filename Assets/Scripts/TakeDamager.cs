using UnityEngine;
using UnityEngine.UI;

public class TakeDamager : MonoBehaviour
{
    [SerializeField] private Button _takeDamageButton;
    [SerializeField] private Health _health;

    private float _damage = 20f;

    private void OnEnable()
    {
        _takeDamageButton.onClick.AddListener(TakeDamage);
    }

    private void OnDisable()
    {
        _takeDamageButton.onClick.RemoveListener(TakeDamage);
    }

    private void TakeDamage()
    {
        _health.TakeDamage(_damage);
    }
}
