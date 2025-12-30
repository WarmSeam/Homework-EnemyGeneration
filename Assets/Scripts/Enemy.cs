using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private float _lifetime = 20f;

    private Vector3 _direction;

    private Coroutine _lifetimeCoroutine;
    private WaitForSeconds _wait;

    public event Action<Enemy> ReturnToPoolRequested;

    private void Awake()
    {
       _wait = new WaitForSeconds(_lifetime);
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

    private void Update()
    {
        Move();
    }

    private IEnumerator Disappear()
    {
        yield return _wait;
        ReturnToPoolRequested?.Invoke(this);
    }

    private void Move()
    {
        transform.position += _direction * _moveSpeed * Time.deltaTime;
    }

    public void SetDirection(Vector3 direction)
    {
        _direction = direction;
    }
}
