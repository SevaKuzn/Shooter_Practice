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
    [SerializeField] private GameObject _effectPrefab;
    [SerializeField] private AudioSource _shootSource;
    [SerializeField] private GameObject _shootEffectPrefab;
    private bool _isUncooldown = true;
    private bool _isTarget;
    private float _targetHP;
    void Update()
    {
        if (Mouse.current.leftButton.isPressed && _isUncooldown)
        {
            Shoot();
            StartCoroutine(Cooldown());
        }
        DebugRay();
    }

    private void Shoot()
    {
        Transform view = _camera.transform;
        Ray ray = new Ray(view.position, view.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask) || !hit.collider.TryGetComponent(out Enemy _enemy))
        {
            GameObject spawn = Instantiate(_effectPrefab, hit.point, view.rotation);
            _isTarget = false;
            StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
            var flash = Instantiate(_shootEffectPrefab, _shootPos.transform);
            _shootSource.Play();
            return;
        }
        if (hit.collider.TryGetComponent(out Enemy enemy))
        {
            _isTarget = true;
            GameObject spawn = Instantiate(_effectPrefab, hit.point, view.rotation);
            StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
            var flash = Instantiate(_shootEffectPrefab, _shootPos.transform);
            _shootSource.Play();
            enemy._health.TakeDamage(_damage, out _targetHP);
            if (_targetHP == 0)
            {
                Destroy(enemy, 1f);
            }
            Destroy(spawn, 2f);
        }
    }

    private void DebugRay()
    {
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out RaycastHit hit, _maxDistance))
        {
            Debug.DrawRay(_camera.transform.position, _camera.transform.forward * hit.distance, Color.red);
        }
        else
        {
            Debug.DrawRay(_camera.transform.position, _camera.transform.forward * _maxDistance, Color.green);
        }
    }

    private IEnumerator DrawShoot(RaycastHit hit, float maxDistance, bool isTarget)
    {
        if (isTarget == true)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, _shootPos.transform.position);
            lineRenderer.SetPosition(1, hit.point);
            yield return new WaitForSeconds(0.01f);
            lineRenderer.positionCount = 0;
        }
        if (isTarget == false)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, _shootPos.transform.position);
            lineRenderer.SetPosition(1, _camera.transform.position + _camera.transform.forward * maxDistance);
            yield return new WaitForSeconds(0.01f);
            lineRenderer.positionCount = 0;
        }
    }

    private IEnumerator Cooldown()
    {
        _isUncooldown = false;
        yield return new WaitForSeconds(_shootCooldown);
        _isUncooldown = true;
    }
}
