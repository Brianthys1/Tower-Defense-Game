using Assets.Scripts.StatePattern;
using System;
using UnityEngine;

public class PauseState : IState
{
    private PauseUI _pauseUI;
    private HUD _hud;
    private readonly GameStateSystem _stateSystem;
    public PauseState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }
    public void Enter()
    {
        _pauseUI = GameObject.FindAnyObjectByType<PauseUI>();
        _hud = GameObject.FindAnyObjectByType<HUD>();
        _pauseUI.NewGameClicked += _pauseUI_NewGameClicked;
        _pauseUI.MenuClicked += _pauseUI_MenuClicked;
        _pauseUI.ReplayClicked += _pauseUI_ReplayClicked;
        _pauseUI.Show();
        _hud.Hide();
    }
    private void _pauseUI_ReplayClicked(object sender, EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.ReplayState);
    }
    private void _pauseUI_MenuClicked(object sender, EventArgs e)
    {
       _stateSystem.StateMachine.MoveToState(_stateSystem.MenuState);
    }

    private void _pauseUI_NewGameClicked(object sender, EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.NewGameState);
    }

    public void Exit()
    {
        _pauseUI.NewGameClicked -= _pauseUI_NewGameClicked;
        _pauseUI.MenuClicked -= _pauseUI_MenuClicked;
        _pauseUI.ReplayClicked -= _pauseUI_ReplayClicked;
        _pauseUI.Hide();
        _hud.Show();
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            _stateSystem.StateMachine.MoveToState(_stateSystem.GameState);
        }
    }
}

