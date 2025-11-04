

using Assets.Scripts.StatePattern;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuState : IState
{
    private readonly GameStateSystem _stateSystem;
    public MenuState(GameStateSystem stateSystem)
    {
        _stateSystem = stateSystem;
    }
    public void Enter()
    {
        AsyncOperation sceneLoad = SceneManager.LoadSceneAsync("Menu");
        sceneLoad.completed += SceneLoad_completed;
    }
    private void SceneLoad_completed(AsyncOperation obj)
    {
        GameObject.FindAnyObjectByType<MenuUI>().NewGameClicked += MenuUI_NewGameClicked;
    }
    private void MenuUI_NewGameClicked(object sender, System.EventArgs e)
    {
        _stateSystem.StateMachine.MoveToState(_stateSystem.NewGameState);
    }
    public void Exit()
    {
       
    }

    public void Update()
    {
        
    }
}
