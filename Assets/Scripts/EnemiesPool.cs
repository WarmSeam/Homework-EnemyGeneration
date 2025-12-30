using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemiesPool : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private int _maxSize = 20;
    
    private IObjectPool<Enemy> _pool;

    private int _defaultCapacity;

    private void Awake()
    {
        _defaultCapacity = _maxSize / 2;

        _pool = new ObjectPool<Enemy>
            (CreateEnemy,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyEnemy,
            collectionCheck: true,
            defaultCapacity: _defaultCapacity,
            maxSize: _maxSize
            );
    }

    public Enemy Get() => _pool.Get(); 
    
    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(_enemyPrefab);
        enemy.gameObject.SetActive( false );
        enemy.ReturnToPoolRequested += _pool.Release;
        return enemy;
    }

    private void OnTakeFromPool(Enemy enemy)
    {
       enemy.gameObject.SetActive(true);
    }

    private void OnReturnedToPool(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    private void OnDestroyEnemy(Enemy enemy)
    {
        enemy.ReturnToPoolRequested -= _pool.Release;
        Destroy(enemy.gameObject);
    }
}
