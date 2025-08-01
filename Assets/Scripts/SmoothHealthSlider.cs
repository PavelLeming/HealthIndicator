using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmoothHealthSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Health _health;

    private float _sliderSpeed = 0.2f;
    private float _offset = 0.0001f;

    private void OnEnable()
    {
        _health.ValueChanged += ChangeValue;
    }

    private void OnDisable()
    {
        _health.ValueChanged -= ChangeValue;
    }

    public void ChangeValue()
    {
        StartCoroutine(SmoothChangeValue());
    }

    private IEnumerator SmoothChangeValue()
    {
        var wait = new WaitForEndOfFrame();

        while (Mathf.Abs(_slider.value - _health.Value / _health.MaxValue) > _offset)
        {
            _slider.value = Mathf.MoveTowards(_slider.value, _health.Value / _health.MaxValue, _sliderSpeed / _health.MaxValue);

            yield return wait;
        }
    }
}
