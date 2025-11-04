using Assets.Scripts.StatePattern;
using UnityEngine;

public class GameStateSystem : MonoBehaviour
{
    public MenuState MenuState { get; private set; }
    public GameState GameState { get; private set; }
    public NewGameState NewGameState { get; private set; }
    public PauseState PauseState { get; private set; }
    public ReplayState ReplayState { get; private set; }
    public GameOverState GameOverState { get; private set; }

    public StateMachine StateMachine { get; private set; }


    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        MenuState = new MenuState(this);
        GameState = new GameState(this);
        NewGameState = new NewGameState(this);
        PauseState = new PauseState(this);
        ReplayState = new ReplayState(this);   
        GameOverState = new GameOverState(this);

        StateMachine = new StateMachine(MenuState);
    }
    private void Update()
    {
        StateMachine.Update();
    }
}

