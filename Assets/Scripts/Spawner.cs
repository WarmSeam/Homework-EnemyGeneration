using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemiesPool), typeof(SpawnPoint))]

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _spawnDelay = 2f;

    private EnemiesPool _pool;
    private SpawnPoint _point;
    private WaitForSeconds _wait;

    private bool _spawning;

    private void Awake()
    {
        _pool = GetComponent<EnemiesPool>();
        _point = GetComponent<SpawnPoint>();

        _wait = new WaitForSeconds(_spawnDelay);
    }

    private void Start()
    {
        _spawning = true;

        StartSpawn();
    }

    private void StartSpawn()
    {
        if (_pool != null && _point != null && _spawning == true)
            StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (_spawning)
        {
            Enemy newEnemy = _pool.Get();
            Target target = _point.GetTarget();

            newEnemy.GetTarget(target);
            newEnemy.transform.position = _point.transform.position;

            yield return _wait;
        }
    }
}
