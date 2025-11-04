using Assets.Scripts.StatePattern;
using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.TowerDefenseGame.Presenter
{
    public class GamePresenter : PresenterBase<GameModel>
    {
        [SerializeField]
        private GameObject _towerAttackVizualizerPrefab;
        [SerializeField]
        private MapPresenter _mapPresenter;
        [SerializeField]
        private GameObject _enemyPrefab;
        [SerializeField]
        private GameObject _goalPrefab;
        //private EnemyPresenter _enemyPresenter;
        private List<EnemyPresenter> _enemyPresenters = new();
        private List<TowerPresenter> _towerPresenters = new();
        private List<RoadBlockPresenter> _roadBlockPresenters = new();
        //[SerializeField] 
        //private int _enemyCount = 10;
        [SerializeField]
        private GameObject _spawnerPrefab;
        [SerializeField]
        private GameObject _towerPrefab;
        [SerializeField]
        private GameObject _roadBlockPrefab;
        private float _moveTimer = 0;
        private float _respawnTimer = 0;
        private float _towerAttackTimer = 0;
        private float _goalAttackedTimer = 0;

        private Renderer _hoveredTileRenderer; // To store the hovered tile's renderer
        private Color _originalTileColor; // To store the original color of the tile
        [SerializeField]
        private Color _hoverColor;
        private CellPresenter _hoveredCellPresenter; // To store the currently hovered tile
        private GameObject _goalInstance;
        [SerializeField]
        private int _maxEnemyCount = 10;
        private bool _canSpawnNewEnemies;

        private Vector3 _goalOriginalScale;
        private GameStatsModel _gameStats;
        private float _enemiesTotalHealth=0;
        private float _totalTime = 0;
        private float _moveTimerMax =1;
        private float _respawnTimerMax=1;

        protected override void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameModel.EnemyModels))
            {
                List<EnemyModel> enemies = Model.EnemyModels.FindAll(x => !x.IsSpawned);
                if (enemies.Count != 0)
                {
                    foreach (EnemyModel item in enemies)
                    {
                        GameObject enemy = Instantiate(_enemyPrefab?.gameObject, transform);
                        enemy.GetComponent<EnemyPresenter>().SetModel(item, _mapPresenter.CoordinateConverter);
                        _enemyPresenters.Add(enemy.GetComponent<EnemyPresenter>());
                        item.PropertyChanged += HandlePropertyChanged;
                        _enemiesTotalHealth += item.Health;
                    }
                }
            }
            if (e.PropertyName == nameof(GameModel.TowerModels))
            {
                // Remove towers no longer in the model
                List<TowerPresenter> toRemove = _towerPresenters
                    .Where(tp => !Model.TowerModels.Any(tm => tm.Position.Equals(tp.Model.Position)))
                    .ToList();

                foreach (var towerPresenter in toRemove)
                {
                    _towerPresenters.Remove(towerPresenter);
                    Destroy(towerPresenter.gameObject); // Remove visual representation
                }

                // Spawn new towers
                List<TowerModel> towers = Model.TowerModels.FindAll(x => !x.IsSpawned);
                if (towers.Count != 0)
                {
                    foreach (TowerModel item in towers)
                    {
                        GameObject tower = Instantiate(_towerPrefab?.gameObject, transform);
                        tower.GetComponent<TowerPresenter>().SetModel(item, _mapPresenter.CoordinateConverter, _towerAttackVizualizerPrefab);
                        _towerPresenters.Add(tower.GetComponent<TowerPresenter>());
                    }
                }
            }
            if (e.PropertyName == nameof(GameModel.RoadBlockModels))
            {
                List<RoadBlockPresenter> toRemove = _roadBlockPresenters  
                    .Where(tp => !Model.RoadBlockModels.Any(tm => tm.Position.Equals(tp.Model.Position)))
                    .ToList();

                foreach (var roadBlockPresenter in toRemove)
                {
                    _roadBlockPresenters.Remove(roadBlockPresenter);
                    Destroy(roadBlockPresenter.gameObject); // Remove visual representation
                }

                List<RoadBlockModel> roadBlockModels = Model.RoadBlockModels.FindAll(x => !x.IsSpawned);
                if (roadBlockModels.Count != 0)
                {
                    foreach (RoadBlockModel item in roadBlockModels)
                    {
                        GameObject roadBlock = Instantiate(_roadBlockPrefab?.gameObject, transform);
                        roadBlock.GetComponent<RoadBlockPresenter>().SetModel(item, _mapPresenter.CoordinateConverter);
                        _roadBlockPresenters.Add(roadBlock.GetComponent<RoadBlockPresenter>());
                    }
                }
            }
            if(e.PropertyName == nameof(EnemyModel.Health))
            {
                _enemiesTotalHealth = 0;
                foreach (var enemy in _enemyPresenters)
                {
                    _enemiesTotalHealth += enemy.Model.Health;
                }
            }
            if (e.PropertyName == nameof(GameStatsModel))
            {
                GameObject.FindAnyObjectByType<HUD>().UpdateText($"Enemies alive: {_gameStats.EnemiesAlive}", $"Goal health: {_gameStats.GoalHealth}",$"Total enemy health: {_gameStats.TotalEnemyHealth}",$"Time: {_gameStats.Time.ToString("F2")}");
            }

        }
        protected void HandleEnemyHit(object sender, EnemyEventArgs e)
        {
            if (sender is GameModel && e is EnemyEventArgs)
            {
                foreach (EnemyPresenter enemyPresenter in _enemyPresenters)
                {
                    if (enemyPresenter.Model == e.Enemy)
                    {
                        --enemyPresenter.Model.Health;
                        break;
                    }
                }
            }
        }
        protected void HandleEnemyDestroyed(object sender, EnemyEventArgs e)
        {
            if (sender is GameModel && e is EnemyEventArgs)
            {
                List<EnemyPresenter> presenterTemp = _enemyPresenters.ToList();
                foreach (EnemyPresenter enemyPresenter in presenterTemp)
                {
                    if (enemyPresenter.Model == e.Enemy)
                    {
                        Model.EnemyModels.Remove(enemyPresenter.Model);
                        _enemyPresenters.Remove(enemyPresenter); //remove from list
                        Destroy(enemyPresenter.gameObject); //remove visual
                        break;
                    }
                }
            }
        }
        protected void HandleGoalHit(object sender, GoalEventArgs e)
        {
            if (sender is GameModel && e is GoalEventArgs)
            {
                e.Goal.Health -= 1;
                float scaleMultiplier = 1.2f; // The maximum scale size
                float animationSpeed = 0.5f; // How quickly the scale changes
                int repeatCount = 1;         // Number of times to scale up and down
                if(_goalInstance!=null)StartCoroutine(AnimateScale(_goalInstance.transform.localScale,repeatCount,animationSpeed,scaleMultiplier, _goalInstance));
            }
        }
        protected void HandleGoalDestroyed(object sender, GoalEventArgs e)
        {
            if (sender is GameModel && e is GoalEventArgs)
            {
               Destroy(_goalInstance);
               Model.GoalModel.Health = 0;
               FindAnyObjectByType<GameStateSystem>().GameState.IsGameOver = true;
            }
        }
        protected void HandleReplay(object sender,EventArgs e)
        {
            Model.StoreReplayCommands();
        }
        private void Start()
        {
            Model = new GameModel(_mapPresenter.Model);
            Model.PropertyChanged += HandlePropertyChanged;
            _goalInstance = Instantiate(_goalPrefab?.gameObject, transform);
            _goalInstance.GetComponent<CellPresenter>().SetModel(Model.Goal);
            _goalInstance.transform.localPosition = _mapPresenter.CoordinateConverter.
                ConvertCoordinateToVector3(Model.Goal.Position);
            _enemyPresenters = new List<EnemyPresenter>();
            foreach (var spawner in Model.Spawners)
            {
                GameObject spawnerInstance = Instantiate(_spawnerPrefab?.gameObject, transform);
                spawnerInstance.GetComponent<CellPresenter>().SetModel(spawner);
                spawnerInstance.transform.localPosition = _mapPresenter.CoordinateConverter.ConvertCoordinateToVector3(spawner.Position);
            }

            _towerPresenters = new List<TowerPresenter>();
            Model.EnemyHit += HandleEnemyHit;
            Model.EnemyDestroyed += HandleEnemyDestroyed;
            Model.GoalDestroyed += HandleGoalDestroyed;
            Model.GoalHit += HandleGoalHit;

            FindAnyObjectByType<GameStateSystem>().ReplayState.Replay += HandleReplay;

            _goalOriginalScale = _goalInstance.transform.localScale;
            _canSpawnNewEnemies = true;
            foreach (var enemy in _enemyPresenters)
            {
                _enemiesTotalHealth += enemy.Model.Health;
            }
            _gameStats = new GameStatsModel(Model.GoalModel.Health, _enemyPresenters.Count, _enemiesTotalHealth, _totalTime);
            _gameStats.PropertyChanged += HandlePropertyChanged;
            GameObject.FindAnyObjectByType<HUD>().UpdateText($"Enemies alive: {_gameStats.EnemiesAlive}", $"Goal health: {_gameStats.GoalHealth}", $"Total enemy health: {_gameStats.TotalEnemyHealth}", $"Time: {_gameStats.Time.ToString("F2")}");
        }

        private void Update()
        {
           
            _moveTimer += Time.deltaTime;
            _respawnTimer += Time.deltaTime;
            _towerAttackTimer += Time.deltaTime;
            _goalAttackedTimer += Time.deltaTime;
            if (_moveTimer > _moveTimerMax)
            {
                Model.MoveEnemies();
                _moveTimer = 0;
            }
            if(_enemyPresenters.Count >= _maxEnemyCount)_canSpawnNewEnemies=false;
            if (_respawnTimer > _respawnTimerMax  && _canSpawnNewEnemies)
            {
                Model.SpawnEnemies();
                _respawnTimer = 0;
            }

            HandleMouseHover();

            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePos = Input.mousePosition;
                Ray ray = Camera.main.ScreenPointToRay(mousePos);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    var cellPresenter = hit.collider.GetComponent<CellPresenter>();
                    if (cellPresenter != null && cellPresenter.CellType == CellType.Buildable && Model.IsReplaying == false)
                    {
                        Model.CommandHistory.ExecuteCommand(new ToggleTowerCommand(Model.TotalTime, cellPresenter.CellModel.Position), Model);
                        //Model.ToggleTower(cellPresenter.CellModel.Position);
                    }
                    if (cellPresenter != null && cellPresenter.CellType == CellType.Road && Model.IsReplaying == false)
                    {
                        Model.CommandHistory.ExecuteCommand(new ToggleRoadBlockCommand(Model.TotalTime, cellPresenter.CellModel.Position), Model);
                    }
                }
            }
             if(!(FindAnyObjectByType<GameStateSystem>().StateMachine.CurrentState is PauseState)) _totalTime += Time.deltaTime;
            _gameStats.TotalEnemyHealth = _enemiesTotalHealth;
            _gameStats.GoalHealth = Model.GoalModel.Health;
            _gameStats.Time = _totalTime;
            _gameStats.EnemiesAlive = _enemyPresenters.Count;


            Model.Update(Time.deltaTime);
        }
        private void HandleMouseHover()
        {
            Vector3 mousePos = Input.mousePosition;
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                var cellPresenter = hit.collider.GetComponent<CellPresenter>();

                // If we are hovering over a new tile, update its color
                if (cellPresenter != null && cellPresenter.CellType == CellType.Buildable|| cellPresenter != null && cellPresenter.CellType == CellType.Road)
                {
                    if (_hoveredCellPresenter != cellPresenter)
                    {
                        // Revert the color of the previous hovered tile
                        RevertHoveredTileColor();

                        // Store the new hovered tile and change its color
                        _hoveredCellPresenter = cellPresenter;
                        ChangeHoveredTileColor(_hoverColor); // Change to desired hover color
                    }
                }
                else
                {
                    // Revert color when not hovering over a buildable tile
                    RevertHoveredTileColor();
                }
            }
            else
            {
                // Revert color when ray is not hitting anything
                RevertHoveredTileColor();
            }
        }

        private void ChangeHoveredTileColor(Color hoverColor)
        {
            if (_hoveredCellPresenter != null)
            {
                // Find the child object with the Renderer that you want to change (adjust the child name accordingly)
                Renderer childRenderer = _hoveredCellPresenter.transform.GetChild(0).GetComponent<Renderer>();  // Access the first child, change index if needed

                if (childRenderer != null)
                {
                    // Store the original color of the child before changing it
                    _originalTileColor = childRenderer.material.color;

                    // Change the color of the child's material
                    childRenderer.material.color = hoverColor;
                }
            }
        }

        private void RevertHoveredTileColor()
        {
            if (_hoveredCellPresenter != null)
            {
                // Revert the color of the hovered child's material to its original color
                Renderer childRenderer = _hoveredCellPresenter.transform.GetChild(0).GetComponent<Renderer>();  // Adjust child index if necessary

                if (childRenderer != null)
                {
                    childRenderer.material.color = _originalTileColor;
                }

                // Reset the hoveredCellPresenter
                _hoveredTileRenderer = null;
                _hoveredCellPresenter = null;
            }

        }


        private IEnumerator ShowTowerAttackVisualizer(List<TowerPresenter> towerPresenters)
        {
            foreach (TowerPresenter presenter in towerPresenters)
            {
                presenter.TowerAttackVizualizerPrefab.SetActive(true);
            }

            yield return new WaitForSeconds(0.5f);

            foreach (TowerPresenter presenter in towerPresenters)
            {
                presenter.TowerAttackVizualizerPrefab.SetActive(false);
            }
        }    
        // Coroutine to handle the scaling animation
        private IEnumerator AnimateScale(Vector3 originalScale, int repeatCount, float animationSpeed, float scaleMultiplier,GameObject ObjectToScale)
        {
            for (int i = 0; i < repeatCount; i++)
            {
                // Scale up
                yield return StartCoroutine(ScaleTo(originalScale * scaleMultiplier, animationSpeed,ObjectToScale));
                // Scale back down
                yield return StartCoroutine(ScaleTo(originalScale, animationSpeed,ObjectToScale));
            }
        }
        private IEnumerator ScaleTo(Vector3 targetScale, float animationSpeed,GameObject ObjectToScale)
        {
            Vector3 startScale = _goalOriginalScale;
            float progress = 0f;

            while (progress < 1f)
            {
                progress += Time.deltaTime / animationSpeed;
                if(ObjectToScale!=null)ObjectToScale.transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
                yield return null; // Wait for the next frame
            }
        }
    }
}
