using Assets.Scripts.StatePattern;
using System;
using UnityEngine;

public class GameOverState : IState
{
    private GameOverUI _gameOverUI;
    private HUD _hud;
    private readonly GameStateSystem _stateSystem;
    public GameOverState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }
    public void Enter()
    {
        _gameOverUI = GameObject.FindAnyObjectByType<GameOverUI>();
        _hud = GameObject.FindAnyObjectByType<HUD>();
        _gameOverUI.NewGameClicked += _gameOverUI_NewGameClicked;
        _gameOverUI.MenuClicked += _gameOverUI_MenuClicked;
        _gameOverUI.ReplayClicked += _gameOverUI_ReplayClicked;
        _gameOverUI.Show();
        _hud.Hide();
    }
    private void _gameOverUI_ReplayClicked(object sender, EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.ReplayState);
    }
    private void _gameOverUI_MenuClicked(object sender, EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.MenuState);
    }

    private void _gameOverUI_NewGameClicked(object sender, EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.NewGameState);
    }

    public void Exit()
    {
        _gameOverUI.NewGameClicked -= _gameOverUI_NewGameClicked;
        _gameOverUI.MenuClicked -= _gameOverUI_MenuClicked;
        _gameOverUI.ReplayClicked -= _gameOverUI_ReplayClicked;
        _gameOverUI.Hide();
        _hud.Show();
    }
    public void Update()
    {

    }
}

