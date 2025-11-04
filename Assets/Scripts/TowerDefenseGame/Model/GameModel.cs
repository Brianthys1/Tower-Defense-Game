using Assets.Scripts.PathFinding;
using MapSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core;
using static PlasticGui.GetProcessName;

namespace Assets.Scripts.TowerDefenseGame.Model
{
    public class EnemyEventArgs : EventArgs
    {
        public EnemyModel Enemy { get; }

        public EnemyEventArgs(EnemyModel enemy)
        {
            Enemy = enemy;
        }
    }
    public class GoalEventArgs : EventArgs
    {
        public GoalModel Goal { get; }

        public GoalEventArgs(GoalModel goal)
        {
           Goal = goal;
        }
    }
    public class TowerEventArgs : EventArgs
    {
        public TowerModel Tower { get; }

        public TowerEventArgs(TowerModel tower)
        {
            Tower = tower;
        }
    }
    public class GameModel:ModelBase
    {
        private static List<ITimedCommand<GameModel>> _replayCommands = new();
        public float TotalTime;

        public bool IsReplaying => _replayCommands.Any();

        public List<EnemyModel> EnemyModels;
        public List<TowerModel> TowerModels;
        public List<RoadBlockModel> RoadBlockModels;
        public List<CellModel> Spawners;
        public CellModel Goal;
        public GoalModel GoalModel;
        private PathFinder<ICoordinate> _pathfinder;
        private MapModel _map;
        public List<CellModel> BuildableTiles;
        public List<CellModel> RoadTiles;
        private List<EnemyModel>_attackingEnemies=new();

        public event EventHandler<EnemyEventArgs> EnemyAttacked;
        public event EventHandler<EnemyEventArgs> EnemyHit;
        public event EventHandler<EnemyEventArgs> EnemyDestroyed;
        public event EventHandler<GoalEventArgs> GoalHit;
        public event EventHandler<GoalEventArgs> GoalDestroyed;

        public CommandHistory<GameModel> CommandHistory { get; set; }

        public GameModel(MapModel map)
        {
            Spawners = new List<CellModel>();
            EnemyModels = new List<EnemyModel>();
            _map = map;
            foreach (var tile in _map.FindTilesOfType(CellType.Spawn))
            {
                Spawners.Add(tile);
            }
            Goal = _map.FindTileOfType(CellType.Goal);
            GoalModel = new GoalModel(Goal.Position);
            _pathfinder = new PathFinder<ICoordinate>(_map.GetRoadCoordinates().ToList(), (cell1, cell2) => cell1.IsAdjacentTo(cell2));

            TowerModels = new List<TowerModel>();

            RoadBlockModels = new List<RoadBlockModel>();

            BuildableTiles = new List<CellModel>();
            foreach (var tile in _map.FindTilesOfType(CellType.Buildable))
            {
                BuildableTiles.Add(tile);
            }
            RoadTiles = new List<CellModel>();
            foreach (var tile in _map.FindTilesOfType(CellType.Road))
            {
               RoadTiles.Add(tile);
            }
            CommandHistory = new CommandHistory<GameModel>();
            
        }
        public void StoreReplayCommands()
        {
            _replayCommands.Clear();
            _replayCommands.AddRange(CommandHistory.UndoStack.OfType<ITimedCommand<GameModel>>().Reverse());
        }
        public void Update(float deltaTime)
        { 
            TotalTime += deltaTime;
            while (IsReplaying && _replayCommands[0].Time <= TotalTime)
            {
                CommandHistory.ExecuteCommand(_replayCommands[0], this);
                _replayCommands.RemoveAt(0);
            }
            CheckIfEnemiesAreDead();
            CheckIfGoalIsDead();
        }

        public void FireGoalHitEvent()
        {
            if(_attackingEnemies != null)
            {
               foreach (var attackingEnemy in _attackingEnemies)
               {
                 OnGoalHit(new GoalEventArgs(GoalModel));
               }
            }
        }

        protected virtual void OnEnemyHit(EnemyEventArgs e)
        {
            EnemyHit?.Invoke(this, e);
        }
        protected virtual void OnEnemyDestroyed(EnemyEventArgs e)
        {
            EnemyDestroyed?.Invoke(this, e);
        }
        protected virtual void OnGoalHit(GoalEventArgs e)
        {
            GoalHit?.Invoke(this, e);
        }
        protected virtual void OnGoalDestroyed(GoalEventArgs e)
        {
           GoalDestroyed?.Invoke(this, e);
        }
        protected virtual void OnEnemyAttacking(EnemyEventArgs e)
        {
            EnemyAttacked?.Invoke(this, e);
        }
        public void SpawnEnemies()
        {
            foreach (var spawner in Spawners)
            {
                EnemyModel enemyModel = new(spawner.Position);
                enemyModel.Path = _pathfinder.FindPath(spawner.Position,Goal.Position);
                enemyModel.End = Goal;
                EnemyModels.Add(enemyModel);
                //TODO enemyModel.PropertyChanged += death();
                enemyModel.EnemyAttacked += HandleEnemyAttacked;
                    
            }
            OnPropertyChanged(nameof(EnemyModels));
        }
        public void MoveEnemies()
        {
            foreach (var enemy in EnemyModels)
            {
              if(enemy.IsAlive) enemy.Move();
            }
            
        }
        public void HandleTowerAttacked(object sender, TowerEventArgs e)
        {           
           List<EnemyModel> enemiesInRange = EnemyModels.Where(x => e.Tower.TowerRange.Contains(x.CurrentTile)).ToList();
           foreach (EnemyModel enemy in enemiesInRange)
           {
              OnEnemyHit(new EnemyEventArgs(enemy));
           }         
        }
        public void HandleEnemyAttacked(object sender, EnemyEventArgs e)
        {
            if (e.Enemy.CurrentTile == GoalModel.Location && !_attackingEnemies.Contains(e.Enemy))
            {
                _attackingEnemies.Add(e.Enemy);
                GoalModel.Health -= 1;
                FireGoalHitEvent();
                e.Enemy.IsAttacking = true;
            }
        }
        public void HandlePathChanged(object sender, EventArgs e)
        {
            _pathfinder = new PathFinder<ICoordinate>(_map.GetRoadCoordinates().ToList(), (cell1, cell2) => cell1.IsAdjacentTo(cell2));
            foreach (var enemy in EnemyModels)
            {
              enemy.Path = _pathfinder.FindPath(enemy.CurrentTile, Goal.Position);
            }
        }
        public void CheckIfEnemiesAreDead()
        {
            List<EnemyModel> enemiesToDestroy = new List<EnemyModel>();

            foreach (EnemyModel enemy in EnemyModels)
            {
                if (enemy.Health <= 0)
                {
                    enemiesToDestroy.Add(enemy);
                }
            }

            foreach (EnemyModel enemy in enemiesToDestroy)
            {
                OnEnemyDestroyed(new EnemyEventArgs(enemy));
            }
        }

        public void CheckIfGoalIsDead()
        {

            if (GoalModel.Health <= 0)
            {
                OnGoalDestroyed(new GoalEventArgs(GoalModel)); 
            }  
        }
        public void ToggleTower(ICoordinate position)
        {
            // Check if a tower already exists at the given position
            TowerModel existingTower = TowerModels.FirstOrDefault(t => t.Position.Equals(position));

            if (existingTower != null)
            {
                // Remove the existing tower
                RemoveTower(existingTower);
            }
            else
            {
                // Spawn a new tower
                SpawnTower(position);
            }
        }

        public void SpawnTower(ICoordinate position)
        {
            // Check if the position is buildable
            CellModel tile = BuildableTiles.FirstOrDefault(t => t.Position.Equals(position) && !t.IsTowerPlaced);
            if (tile != null)
            {
                TowerModel towerModel = new(position);
                TowerModels.Add(towerModel);
                tile.IsTowerPlaced = true; // Update the tile state
                OnPropertyChanged(nameof(TowerModels));
                towerModel.TowerAttacked += HandleTowerAttacked;
            }
        }

        public void RemoveTower(TowerModel tower)
        {
            // Check if the tower exists
            if (TowerModels.Contains(tower))
            {
                TowerModels.Remove(tower);

                // Update the corresponding tile state
                CellModel tile = BuildableTiles.FirstOrDefault(t => t.Position.Equals(tower.Position));
                if (tile != null)
                {
                    tile.IsTowerPlaced = false;
                }

                OnPropertyChanged(nameof(TowerModels));
            }
        }
        public void ToggleRoadBlock(ICoordinate position)
        {
            // Check if a tower already exists at the given position
            RoadBlockModel existingRoadBlock = RoadBlockModels.FirstOrDefault(t => t.Position.Equals(position));

            if (existingRoadBlock != null)
            {
                // Remove the existing tower
                RemoveRoadBlock(existingRoadBlock);
            }
            else
            {
                // Spawn a new tower
                SpawnRoadBlock(position);
            }
        }
        public void SpawnRoadBlock(ICoordinate position)
        {
            // Check if the position is buildable
            CellModel tile = RoadTiles.FirstOrDefault(t => t.Position.Equals(position) && !t.IsTowerPlaced);
            if (tile != null)
            {
                RoadBlockModel roadBlockModel = new(position);
                RoadBlockModels.Add(roadBlockModel);
                tile.IsBlockPlaced = true; // Update the tile state
                roadBlockModel.PathChanged += HandlePathChanged;
                tile.CellType = CellType.Grass;
                roadBlockModel.ChangePath();
                OnPropertyChanged(nameof(RoadBlockModels));
            }
        }
        public void RemoveRoadBlock(RoadBlockModel roadBlockModel)
        {
            if (RoadBlockModels.Contains(roadBlockModel))
            {
                RoadBlockModels.Remove(roadBlockModel);

                // Update the corresponding tile state
                CellModel tile = RoadTiles.FirstOrDefault(t => t.Position.Equals(roadBlockModel.Position));
                if (tile != null)
                {
                    tile.IsBlockPlaced = false;
                }
                tile.CellType = CellType.Road;
                roadBlockModel.ChangePath();
                roadBlockModel.PathChanged -= HandlePathChanged;
                OnPropertyChanged(nameof(RoadBlockModels));
            }
        }

    }
}
