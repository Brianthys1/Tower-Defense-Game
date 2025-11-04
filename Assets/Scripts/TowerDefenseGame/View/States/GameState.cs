using Assets.Scripts.StatePattern;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameState : IState
{
    private readonly GameStateSystem _stateSystem;
    private PauseUI _pauseUI;
    public bool IsGameOver { get; set; }=false;

    public GameState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }


    public void Enter()
    {
        _pauseUI = GameObject.FindAnyObjectByType<PauseUI>();
        _pauseUI.Hide();
        if (SceneManager.GetActiveScene().name != "Gameplay")
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    public void Exit()
    {

    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _stateSystem.StateMachine.MoveToState(_stateSystem.PauseState);
        }
        if (IsGameOver == true)
        {
          _stateSystem.StateMachine.MoveToState(_stateSystem.GameOverState);
          IsGameOver = false;
        }

    }
}
