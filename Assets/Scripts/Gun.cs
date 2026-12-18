using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private Player _player;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            _player._health.TakeDamage(_damage);
        }
    }
}
