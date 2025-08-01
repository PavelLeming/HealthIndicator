using UnityEngine;
using UnityEngine.UI;

public class HealthRestorer : MonoBehaviour
{
    [SerializeField] private Button _restoreHealthButton;
    [SerializeField] private HealthSlider _slider;
    [SerializeField] private SmoothHealthSlider _smoothSlider;
    [SerializeField] private HealthText _text;
    [SerializeField] private Health _health;

    private float _healthRestore = 50f;

    private void OnEnable()
    {
        _restoreHealthButton.onClick.AddListener(RestoreHealth);
    }

    private void OnDisable()
    {
        _restoreHealthButton.onClick.RemoveListener(RestoreHealth);
    }

    private void RestoreHealth()
    {
        _health.RestoreHealth(_healthRestore);
        _text.ChangeValue(_health.Value, _health.MaxValue);
        _slider.ChangeValue(_health.Value, _health.MaxValue);
        _smoothSlider.ChangeValue(_health.Value, _health.MaxValue);
    }
}
