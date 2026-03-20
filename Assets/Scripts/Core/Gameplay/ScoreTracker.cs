using UnityEngine;

public class ScoreTracker : MonoBehaviour
{
    [SerializeField] 
    private Transform _player;

    private float _startY;
    private float _maxHeight;

    public int CurrentScore => Mathf.Max(0, Mathf.FloorToInt(_maxHeight - _startY));

    private void Start()
    {
        _startY = _player.position.y;
        _maxHeight = _startY;
    }

    private void Update()
    {
        if (_player == null)
            return;

        if (_player.position.y > _maxHeight)
            _maxHeight = _player.position.y;
    }
}