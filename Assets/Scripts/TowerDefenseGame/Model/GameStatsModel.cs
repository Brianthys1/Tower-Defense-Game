

public class GameStatsModel:ModelBase
{
    private float _goalHealth;
    private int _enemiesAlive;
    private float _totalEnemyHealth;
    private float _time;
    public GameStatsModel(float goalHealth, int enemiesAlive, float totalEnemyHealth, float time)
    {
        _goalHealth = goalHealth;
        _enemiesAlive = enemiesAlive;
        _totalEnemyHealth = totalEnemyHealth;
        _time = time;
    }

    public float GoalHealth
    {
        get => _goalHealth;
        set
        {
            if (_goalHealth == value) return;
            _goalHealth = value;
            OnPropertyChanged(nameof(GameStatsModel));
        }
    }
    public int EnemiesAlive
    {
        get => _enemiesAlive;
        set
        {
            if (_enemiesAlive == value) return;
            _enemiesAlive = value;
            OnPropertyChanged(nameof(GameStatsModel));
        }
    }
    public float TotalEnemyHealth
    {
        get => _totalEnemyHealth;
        set
        {
            if (_totalEnemyHealth == value) return;
            _totalEnemyHealth= value;
            OnPropertyChanged(nameof(GameStatsModel));
        }
    }
    public float Time
    {
        get => _time;
        set
        {
            if (_time == value) return;
            _time = value;
            OnPropertyChanged(nameof(GameStatsModel));
        }
    }


}
