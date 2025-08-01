using UnityEngine;
using UnityEngine.UI;

public class TakeDamager : MonoBehaviour
{
    [SerializeField] private Button _takeDamageButton;
    [SerializeField] private HealthSlider _slider;
    [SerializeField] private SmoothHealthSlider _smoothSlider;
    [SerializeField] private HealthText _text;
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
        _text.ChangeValue(_health.Value, _health.MaxValue);
        _slider.ChangeValue(_health.Value, _health.MaxValue);
        _smoothSlider.ChangeValue(_health.Value, _health.MaxValue);
    }
}
