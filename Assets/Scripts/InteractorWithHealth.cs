using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractorWithHealth : MonoBehaviour
{
    [SerializeField] private Button _takeDamageButton;
    [SerializeField] private Button _restoreHealthButton;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Slider _smoothHealthSlider;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private Health _health;

    private float _damage = 20f;
    private float _restoreHealth = 50f;
    private float _sliderSpeed = 0.2f;

    private void OnEnable()
    {
        _takeDamageButton.onClick.AddListener(TakeDamage);
        _restoreHealthButton.onClick.AddListener(RestoreHealth);
    }

    private void OnDisable()
    {
        _takeDamageButton.onClick.RemoveListener(TakeDamage);
        _restoreHealthButton.onClick.RemoveListener(RestoreHealth);
    }

    private void Update()
    {
        _smoothHealthSlider.value = Mathf.MoveTowards(_smoothHealthSlider.value, _health.HealthPoints / _health.MaxHealth, _sliderSpeed / _health.MaxHealth);
    }

    private void TakeDamage()
    {
        _health.TakeDamage(_damage);
        _healthSlider.value = _health.HealthPoints / _health.MaxHealth;
        _healthText.text = $"{_health.HealthPoints}/{_health.MaxHealth}";
    }

    private void RestoreHealth()
    {
        _health.RestoreHealth(_restoreHealth);
        _healthSlider.value = _health.HealthPoints / _health.MaxHealth;
        _healthText.text = $"{_health.HealthPoints}/{_health.MaxHealth}";
    }
}
