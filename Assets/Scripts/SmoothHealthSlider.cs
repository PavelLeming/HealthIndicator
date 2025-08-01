using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmoothHealthSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    private float _sliderSpeed = 0.2f;
    private float _offset = 0.0001f;

    public void ChangeValue(float health, float maxHealth)
    {
        StartCoroutine(SmoothChangeValue(health, maxHealth));
    }

    private IEnumerator SmoothChangeValue(float health, float maxHealth)
    {
        var wait = new WaitForEndOfFrame();

        while (Mathf.Abs(_slider.value - health / maxHealth) > _offset)
        {
            _slider.value = Mathf.MoveTowards(_slider.value, health / maxHealth, _sliderSpeed / maxHealth);

            yield return wait;
        }
    }
}
