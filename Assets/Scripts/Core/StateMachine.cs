using System.Collections.Generic;

public class StateMachine
{
    private Dictionary<StateIdentifier, IState> _states = new();
    private IState _currentState;

    public void AddState(StateIdentifier id, IState state)
    {
        _states[id] = state;
    }

    public void SetState(StateIdentifier id)
    {
        _currentState?.Exit();

        _currentState = _states[id];
        _currentState.Enter();
    }

    public void Tick()
    {
        _currentState?.Tick();
    }
}