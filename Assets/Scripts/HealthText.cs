using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    public void ChangeValue(float health, float maxHealth)
    {
        _text.text = $"{health}/{maxHealth}";
    }
}
