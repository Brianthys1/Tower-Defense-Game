using Assets.Scripts.StatePattern;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReplayState : IState
{
    private readonly GameStateSystem _stateSystem;
    public event EventHandler Replay;
   // private PauseUI _pauseUI;

    public ReplayState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }
    public void Enter()
    {
       // _pauseUI = GameObject.FindAnyObjectByType<PauseUI>();
       // _pauseUI.Hide();
        SceneManager.LoadScene("Gameplay");
        // GamePresenter gamePresenter = GameObject.FindAnyObjectByType<GamePresenter>();
        // if (gamePresenter != null)
        //{
        //    gamePresenter.Model.StoreReplayCommands();

        // }
        OnReplay();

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

    }
    protected virtual void OnReplay()
    {
        Replay?.Invoke(this,EventArgs.Empty);
    }
}
