using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Target _targetPrefab;
    [SerializeField] private float _maxDistance = 30;

    private Target _target;
    private Color _color;

    private void Awake()
    {
        GetComponent<Collider>().enabled = false;

        ChooseRandomColor();
        CreateTarget();
    }

    public Target GetTarget() => _target;

    private void ChooseRandomColor()
    {
        Renderer renderer = GetComponent<Renderer>();

        renderer.material.color = Random.ColorHSV();
        _color = renderer.material.color;
    }

    private void CreateTarget()
    {
        Vector3 position = AssignPosition();
        _target = Instantiate(_targetPrefab, position, transform.rotation, transform);
        _target.GetColor(_color);
    }

    private Vector3 AssignPosition()
    {
        float positionX = Random.Range(_maxDistance * -1, _maxDistance);
        float positionZ = Random.Range(_maxDistance * -1, _maxDistance);

        return transform.position + new Vector3(positionX, 0, positionZ);
    }
}
