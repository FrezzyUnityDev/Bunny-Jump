using System.Collections;
using UnityEngine;

public class GameEntryPoint : MonoBehaviour
{
    private StateMachine _stateMachine;

    private StateIdentifier _mainMenuState = StateIdentifier.FromState<MainMenuState>();
    private StateIdentifier _gameState = StateIdentifier.FromState<GameplayState>();

    private RecordsService _recordsService;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Initialize()
    {
        _stateMachine = new StateMachine();

        _recordsService = new RecordsService();
        _recordsService.Load();

        var mainMenu = new MainMenuState(OnStartGame, _recordsService);
        var game = new GameplayState(_recordsService, OnExitToMenu);

        _stateMachine.AddState(_mainMenuState, mainMenu);
        _stateMachine.AddState(_gameState, game);

        StartCoroutine(StartGameFlow());
    }

    private IEnumerator StartGameFlow()
    {
        yield return new WaitForSeconds(2.5f);

        _stateMachine.SetState(_mainMenuState);
    }

    private void Update()
    {
        _stateMachine.Tick();
    }

    private void OnStartGame()
    {
        _stateMachine.SetState(_gameState);
    }

    private void OnExitToMenu()
    {
        _stateMachine.SetState(_mainMenuState);
    }
}