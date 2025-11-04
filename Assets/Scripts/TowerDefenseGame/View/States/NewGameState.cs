using Assets.Scripts.StatePattern;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameState : IState
{
    private readonly GameStateSystem _stateSystem;
    public NewGameState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }
    public void Enter()
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Gameplay");
        loadOperation.completed += (op) =>
        _stateSystem.StateMachine.MoveToState(_stateSystem.GameState);
    }
    public void Exit()
    {
    }

    public void Update()
    {
    }
}
