using UnityEngine;
using System;
using Object = UnityEngine.Object;

public class MainMenuState : IState
{
    private readonly Action _onStartGame;

    private MainMenuView _menuView;
    private RecordsView _recordsView;
    private PrivacyPolicyView _privacyPolicyView;

    private RecordsService _recordsService;

    private bool _initialized;

    public MainMenuState(Action onStartGame, RecordsService recordsService)
    {
        _onStartGame = onStartGame;
        _recordsService = recordsService;
    }

    public void Enter()
    {
        _initialized = false;
        SceneLoader.Load("Menu");
    }

    public void Exit()
    {
        if (_menuView != null)
        {
            _menuView.OnStartClicked -= StartGame;
            _menuView.OnRecordsClicked -= OpenRecords;
            _menuView.OnPrivacyClicked -= OpenPrivacy;
        }

        if (_recordsView != null)
            _recordsView.OnBackClicked -= CloseRecords;

        if (_privacyPolicyView != null)
            _privacyPolicyView.OnBackClicked -= ClosePrivacy;
    }

    public void Tick()
    {
        if (_initialized) return;

        _menuView = Object.FindFirstObjectByType<MainMenuView>();
        _recordsView = Object.FindFirstObjectByType<RecordsView>();
        _privacyPolicyView = Object.FindFirstObjectByType<PrivacyPolicyView>();

        if (_menuView == null || _recordsView == null || _privacyPolicyView == null)
            return;
        
        _menuView.OnStartClicked += StartGame;
        _menuView.OnRecordsClicked += OpenRecords;
        _menuView.OnPrivacyClicked += OpenPrivacy;
        
        _recordsView.OnBackClicked += CloseRecords;
        _privacyPolicyView.OnBackClicked += ClosePrivacy;

        _initialized = true;
        
        _recordsView.Hide();
        _privacyPolicyView.Hide();
    }

    private void StartGame()
    {
        _onStartGame?.Invoke();
    }

    private void OpenRecords()
    {
        var bestRecords = _recordsService.GetBestRecord();
        _recordsView.Show(bestRecords);
    }

    private void CloseRecords()
    {
        _recordsView.Hide();
    }

    private void OpenPrivacy()
    {
        _privacyPolicyView.Show();
    }

    private void ClosePrivacy()
    {
        _privacyPolicyView.Hide();
    }
}