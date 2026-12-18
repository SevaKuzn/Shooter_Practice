using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class Gun : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private float _maxDistance;
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _layerMask;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
        DebugRay();
    }

    private void Shoot()
    {
        Transform view = _camera.transform;
        Ray ray = new Ray(view.position, view.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask))
        {
            return;
        }
        if (hit.collider.TryGetComponent(out Player player))
        {
            player._health.TakeDamage(_damage);
        }
    }

    private void DebugRay()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, _maxDistance))
        {
            Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.red);
        }
        else
        {
            Debug.DrawRay(transform.position, transform.forward * _maxDistance, Color.green);
        }
    }
}
