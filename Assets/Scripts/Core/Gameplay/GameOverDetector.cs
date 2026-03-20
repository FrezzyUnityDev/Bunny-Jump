using System;
using UnityEngine;

public class GameOverDetector : MonoBehaviour
{
    [SerializeField] 
    private Transform _player;
    
    [SerializeField] 
    private Camera _camera;
    
    [SerializeField] 
    private float _deathOffset = 6f;

    public event Action OnGameOver;

    private bool _isGameOver;

    private void Update()
    {
        if (_isGameOver || _player == null || _camera == null)
            return;

        if (_player.position.y < _camera.transform.position.y - _deathOffset)
        {
            _isGameOver = true;
            OnGameOver?.Invoke();
        }
    }

    public void ResetState()
    {
        _isGameOver = false;
    }
}