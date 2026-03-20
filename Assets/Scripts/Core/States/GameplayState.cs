using System;
using UnityEngine;

public class GameplayState : IState
{
    private readonly RecordsService _recordsService;
    private readonly Action _onExit;

    private GameHudView _hudView;
    private ScoreTracker _scoreTracker;
    private PauseView _pauseView;
    private GameOverView _gameOverView;
    private GameOverDetector _gameOverDetector;

    private bool _initialized;
    private bool _isPaused;
    private bool _isGameOver;

    public GameplayState(RecordsService recordsService, Action onExit)
    {
        _recordsService = recordsService;
        _onExit = onExit;
    }

    public void Enter()
    {
        _initialized = false;
        _isPaused = false;
        _isGameOver = false;
        Time.timeScale = 1f;

        SceneLoader.Load("Game", OnSceneLoaded);
    }

    public void Exit()
    {
        Time.timeScale = 1f;

        if (_hudView != null)
            _hudView.OnPauseClicked -= OnPauseClicked;

        if (_pauseView != null)
        {
            _pauseView.OnResumeClicked -= OnResumeClicked;
            _pauseView.OnExitClicked -= OnExitClicked;
        }

        if (_gameOverView != null)
        {
            _gameOverView.OnPlayAgainClicked -= OnPlayAgainClicked;
            _gameOverView.OnBackClicked -= OnBackToMenuClicked;
        }

        if (_gameOverDetector != null)
            _gameOverDetector.OnGameOver -= OnGameOver;
    }

    public void Tick()
    {
        if (!_initialized)
            return;

        if (!_isPaused && !_isGameOver)
            _hudView.SetScore(_scoreTracker.CurrentScore);
    }

    private void OnSceneLoaded()
    {
        var hudObject = GameObject.Find("GameHudView");
        var scoreObject = GameObject.Find("ScoreTracker");
        var pauseObject = GameObject.Find("PauseView");
        var gameOverObject = GameObject.Find("GameOverView");
        var detectorObject = GameObject.Find("GameOverDetector");

        if (hudObject == null || scoreObject == null || pauseObject == null ||
            gameOverObject == null || detectorObject == null)
        {
            return;
        }

        _hudView = hudObject.GetComponent<GameHudView>();
        _scoreTracker = scoreObject.GetComponent<ScoreTracker>();
        _pauseView = pauseObject.GetComponent<PauseView>();
        _gameOverView = gameOverObject.GetComponent<GameOverView>();
        _gameOverDetector = detectorObject.GetComponent<GameOverDetector>();

        if (_hudView == null || _scoreTracker == null || _pauseView == null ||
            _gameOverView == null || _gameOverDetector == null)
        {
            return;
        }

        _hudView.OnPauseClicked += OnPauseClicked;

        _pauseView.OnResumeClicked += OnResumeClicked;
        _pauseView.OnExitClicked += OnExitClicked;

        _gameOverView.OnPlayAgainClicked += OnPlayAgainClicked;
        _gameOverView.OnBackClicked += OnBackToMenuClicked;

        _gameOverDetector.OnGameOver += OnGameOver;
        _gameOverDetector.ResetState();

        _pauseView.Hide();
        _gameOverView.Hide();
        _hudView.SetScore(0);

        _initialized = true;
    }

    private void OnPauseClicked()
    {
        if (_isGameOver) return;

        _isPaused = true;
        Time.timeScale = 0f;
        _pauseView.Show();
    }

    private void OnResumeClicked()
    {
        _isPaused = false;
        Time.timeScale = 1f;
        _pauseView.Hide();
    }

    private void OnExitClicked()
    {
        SaveScore();
        Time.timeScale = 1f;
        _onExit?.Invoke();
    }

    private void OnGameOver()
    {
        if (_isGameOver) return;

        _isGameOver = true;
        Time.timeScale = 0f;

        var finalScore = _scoreTracker.CurrentScore;
        SaveScore();

        _gameOverView.Show(finalScore);
    }

    private void OnPlayAgainClicked()
    {
        Time.timeScale = 1f;
        Enter();
    }

    private void OnBackToMenuClicked()
    {
        Time.timeScale = 1f;
        _onExit?.Invoke();
    }

    private void SaveScore()
    {
        if (_scoreTracker == null) return;

        var finalScore = _scoreTracker.CurrentScore;
        _recordsService.AddRecord(finalScore);
    }
}