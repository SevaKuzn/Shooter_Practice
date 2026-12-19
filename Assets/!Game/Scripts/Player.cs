using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _damage;

    public Health _health;

    private void Start()
    {
        _health = new Health(0, _maxHealth);
    }

}
