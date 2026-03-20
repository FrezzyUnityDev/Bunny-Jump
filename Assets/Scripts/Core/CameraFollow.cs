using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] 
    private Transform _target;
    
    [SerializeField] 
    private float _offsetY = 2f;

    private float _maxY;

    private void Start()
    {
        _maxY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (_target == null) return;

        var targetY = _target.position.y + _offsetY;

        if (targetY > _maxY)
        {
            _maxY = targetY;

            transform.position = Vector3.Lerp(
                transform.position,
                new Vector3(transform.position.x, _maxY, transform.position.z),
                Time.deltaTime * 5f
            );
        }
    }
}