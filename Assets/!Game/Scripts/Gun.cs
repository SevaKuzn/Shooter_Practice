using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Gun : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private float _maxDistance;
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private GameObject _shootPos;
    [SerializeField] private float _shootCooldown;
    private bool _isCooldown;
    private bool _isTarget;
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
            _isTarget = false;
            Debug.Log(_isTarget);
            //StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
            return;
        }
        if (hit.collider.TryGetComponent(out Enemy enemy))
        {
            Debug.Log(_isTarget);
            _isTarget = true;
            //StartCoroutine(DrawShoot(hit));
            enemy._health.TakeDamage(_damage);
        }
        StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
    }

    private void DebugRay()
    {
        if (Physics.Raycast(_camera.transform.position, transform.forward, out RaycastHit hit, _maxDistance))
        {
            Debug.DrawRay(_camera.transform.position, transform.forward * hit.distance, Color.red);
        }
        else
        {
            Debug.DrawRay(_camera.transform.position, transform.forward * _maxDistance, Color.green);
        }
    }

    private IEnumerator DrawShoot(RaycastHit hit, float _maxDistace, bool isTarget)
    {
        if (isTarget)
        {
            lineRenderer.SetPosition(0, _shootPos.transform.position);
            lineRenderer.SetPosition(1, hit.point);
            yield return new WaitForSeconds(0.5f);
            lineRenderer.SetPosition(1, _shootPos.transform.position);
        }
        if (!isTarget)
        {
            lineRenderer.SetPosition(0, _shootPos.transform.position);
            lineRenderer.SetPosition(1, _camera.transform.position * _maxDistance);
            yield return new WaitForSeconds(0.5f);
            lineRenderer.SetPosition(1, _shootPos.transform.position);
        }
    }
}
