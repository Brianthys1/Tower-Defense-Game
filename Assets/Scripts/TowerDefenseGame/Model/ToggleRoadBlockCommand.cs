using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;

public class ToggleRoadBlockCommand : ITimedCommand<GameModel>
{
    private readonly ICoordinate _position;
    public float Time { get; }
    public ToggleRoadBlockCommand(float time, ICoordinate position)
    {
        _position = position;
        Time = time;
    }
    public void Execute(GameModel context)
    {
        context.ToggleRoadBlock(_position);
    }
    public void Undo(GameModel context)
    {

    }
}

