using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Renderer))]

public class Target : MonoBehaviour
{
    [SerializeField] private int _waypointsCount = 2;
    [SerializeField] private float _maxDistance = 2;
    [SerializeField] private float _speed = 2f;

    private List<Vector3> _waypoints;
    private int _currentWaypoint = 0;

    private void Awake()
    {
        if (_waypointsCount <= 0)
            _waypointsCount = 1;

        _waypoints = new List<Vector3>();

        CreatePoints();

        transform.position = _waypoints[_currentWaypoint];
    }

    private void Update()
    {
        if (_waypoints.Count > 1)
            Move();
    }

    public void GetColor(Color color)
    {
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.color = color;
    }

    private void CreatePoints()
    {
        for (int i = 0; i < _waypointsCount; i++)
            _waypoints.Add(AssignRandomPosition());
    }

    private void Move()
    {
        float distance = Vector3.Distance(transform.position, _waypoints[_currentWaypoint]);

        if (distance < 0.1f)
            _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Count;

        transform.LookAt(_waypoints[_currentWaypoint]);
        transform.position = Vector3.MoveTowards(transform.position, _waypoints[_currentWaypoint], _speed * Time.deltaTime);
    }

    private Vector3 AssignRandomPosition()
    {
        float positionX = Random.Range(_maxDistance * -1, _maxDistance);
        float positionZ = Random.Range(_maxDistance * -1, _maxDistance);

        return transform.position + new Vector3(positionX, 0, positionZ);
    }
}
