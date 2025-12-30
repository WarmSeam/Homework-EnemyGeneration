using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField] private List<SpawnPoint> _points;
    [SerializeField] private EnemiesPool _pool;
    [SerializeField] private float _spawnDelay = 2f;

    private WaitForSeconds _wait;
    private bool _spawning;

    private void Awake()
    {
        _wait = new WaitForSeconds(_spawnDelay);
    }

    private void Start()
    {
        _spawning = true;

        StartSpawn();
    }

    private void StartSpawn()
    {
        if (_pool != null && _points != null && _spawning == true)
        {
            StartCoroutine(Spawn());
        }

    }

    private IEnumerator Spawn()
    {
        while (_spawning)
        {
            int randomPoint = Random.Range(0, _points.Count);

            Enemy newEnemy = _pool.Get();

            newEnemy.transform.position = _points[randomPoint].transform.position;
            newEnemy.transform.rotation = AssignDirection();

            newEnemy.SetDirection(newEnemy.transform.forward);
            yield return _wait;
        }
    }

    private Quaternion AssignDirection()
    {
        float angle = Random.Range(0, 361);

        Quaternion rotation = Quaternion.Euler(0, angle, 0);

        return rotation.normalized;
    }
}
