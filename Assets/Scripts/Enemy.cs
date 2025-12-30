using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 70f;
    [SerializeField] private float _lifetime = 10f;

    private Rigidbody _rigidbody;
    private Target _target;

    private Coroutine _lifetimeCoroutine;
    private WaitForSeconds _wait;

    public event Action<Enemy> ReturnToPoolRequested;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _wait = new WaitForSeconds(_lifetime);

        _rigidbody.useGravity = false;
    }

    private void OnEnable()
    {
        _lifetimeCoroutine = StartCoroutine(Disappear());
    }

    private void OnDisable()
    {
        if (_lifetimeCoroutine != null)
        {
            StopCoroutine(_lifetimeCoroutine);
            _lifetimeCoroutine = null;
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Target>())
            ReturnToPoolRequested?.Invoke(this);
    }

    private IEnumerator Disappear()
    {
        yield return _wait;
        ReturnToPoolRequested?.Invoke(this);
    }

    private void Move()
    {
        if (_target != null)
        {
            transform.LookAt(_target.transform.position);

            Vector3 direction = (_target.transform.position - transform.position).normalized;
            _rigidbody.MovePosition(transform.position + direction * _moveSpeed * Time.deltaTime);
        }
    }

    public void GetTarget(Target target)
    {
        if (target != null)
            _target = target;
        else
            transform.rotation = Quaternion.identity;
    }
}
