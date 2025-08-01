using UnityEngine;
using UnityEngine.UI;

public class HealthSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    public void ChangeValue(float health, float maxHealth)
    {
        _slider.value = health / maxHealth;
    }
}
