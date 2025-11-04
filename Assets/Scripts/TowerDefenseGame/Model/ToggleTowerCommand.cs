using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;
public class ToggleTowerCommand : ITimedCommand<GameModel>
 {
        private readonly ICoordinate _position;
        public float Time { get; }
        public ToggleTowerCommand(float time, ICoordinate position)
        {
            _position = position;
            Time = time;
        }
        public void Execute(GameModel context)
        {
            context.ToggleTower(_position);
        }
        public void Undo(GameModel context)
        {

        }
 }

