using UnityEngine;
using UnityEngine.UI;

public class HealthRestorer : MonoBehaviour
{
    [SerializeField] private Button _restoreHealthButton;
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
    }
}
