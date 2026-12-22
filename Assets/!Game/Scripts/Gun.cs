using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Experimental.GraphView.GraphView;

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
    [SerializeField] private float _recoilKick = 3f;
    [SerializeField] private float _recoilDuration = 0.05f;
    [SerializeField] private float _recoilRecoveryTime = 0.2f;

    private bool _isUncooldown = true;
    private bool _isTarget;
    private float _targetHP;

    private Quaternion _startLocalRotation;
    private Quaternion _recoilTargetRotation;

    private void Start()
    {
        _startLocalRotation = transform.localRotation;
        _recoilTargetRotation = _startLocalRotation * Quaternion.AngleAxis(_recoilKick, Vector3.back);
    }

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
        StartCoroutine(RecoilAnimation());

        Transform view = _camera.transform;
        Ray ray = new Ray(view.position, view.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _layerMask) || !hit.collider.TryGetComponent(out Enemy _enemy))
        {
            Vector3 endPoint = ray.GetPoint(_maxDistance);
            GameObject spawn = Instantiate(_effectPrefab, endPoint, view.rotation);

            _isTarget = false;
            StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
            _shootSource.Play();

            Destroy(spawn, 1f);
            return;
        }

        if (hit.collider.TryGetComponent(out Enemy enemy))
        {
            _isTarget = true;
            GameObject spawn = Instantiate(_effectPrefab, hit.point, view.rotation);
            StartCoroutine(DrawShoot(hit, _maxDistance, _isTarget));
            enemy._health.TakeDamage(_damage, out _targetHP);

            if (_targetHP == 0)
            {
                Destroy(enemy.gameObject);
            }
            Destroy(spawn, 1f);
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
        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, _shootPos.transform.position);

        if (isTarget)
        {
            lineRenderer.SetPosition(1, hit.point);
        }
        else
        {
            lineRenderer.SetPosition(1, _camera.transform.position + _camera.transform.forward * maxDistance);
        }
        var flash = Instantiate(_shootEffectPrefab, _shootPos.transform);
        _shootSource.Play();

        yield return new WaitForSeconds(0.01f);

        lineRenderer.positionCount = 0;
        Destroy(flash, 0.1f);
    }

    private IEnumerator Cooldown()
    {
        _isUncooldown = false;
        yield return new WaitForSeconds(_shootCooldown);
        _isUncooldown = true;
    }

    private IEnumerator RecoilAnimation()
    {
        float elapsed = 0f;
        while (elapsed < _recoilDuration)
        {
            transform.localRotation = Quaternion.Lerp(_startLocalRotation, _recoilTargetRotation, elapsed / _recoilDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < _recoilRecoveryTime)
        {
            transform.localRotation = Quaternion.Lerp(_recoilTargetRotation, _startLocalRotation, elapsed / _recoilRecoveryTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localRotation = _startLocalRotation;
    }
}