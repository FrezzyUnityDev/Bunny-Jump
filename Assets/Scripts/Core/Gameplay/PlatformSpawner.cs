using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField] 
    private GameObject _shortPlatformPrefab;
    
    [SerializeField] 
    private GameObject _longPlatformPrefab;

    [SerializeField] 
    private Transform _player;
    
    [SerializeField] 
    private Camera _camera;

    [SerializeField] 
    private float _spawnOffsetY = 8f;
    
    [SerializeField] 
    private float _distanceBetweenPlatforms = 1.5f;
    
    [SerializeField] 
    private float _maxHorizontalStep = 1.8f;

    private float _lastSpawnY;
    private float _lastSpawnX;
    private float _randomX;

    private void Start()
    {
        _lastSpawnX = 0f;
        _lastSpawnY = _player.position.y + 2f;
    }

    private void Update()
    {
        while (_lastSpawnY < _player.position.y + _spawnOffsetY)
        {
            SpawnPlatform();
        }
    }

    private void SpawnPlatform()
    {
        _lastSpawnY += _distanceBetweenPlatforms;

        var prefabToSpawn = Random.value > 0.5f
            ? _shortPlatformPrefab
            : _longPlatformPrefab;

        var halfWidth = _camera.orthographicSize * _camera.aspect;

        var padding = 0.8f;
        var minX = -halfWidth + padding;
        var maxX = halfWidth - padding;
        
        if (Random.value < 0.7f)
        {
            _randomX = Random.Range(
                _lastSpawnX - _maxHorizontalStep,
                _lastSpawnX + _maxHorizontalStep
            );
        }
        else
        {
            _randomX = Random.Range(minX, maxX);
        }

        _randomX = Mathf.Clamp(_randomX, minX, maxX);

        Instantiate(prefabToSpawn, new Vector3(_randomX, _lastSpawnY, 0f), Quaternion.identity);

        _lastSpawnX = _randomX;
    }
}