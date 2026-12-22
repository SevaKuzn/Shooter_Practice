using UnityEngine;
using TMPro;

public class HealthText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private Player player;
    private float _currentHp;

    void FixedUpdate()
    {
        _currentHp = player._health.CurrentHealth;
        _healthText.text = $"HP: {_currentHp.ToString()}";
    }
}
