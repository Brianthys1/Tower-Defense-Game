

using MapSystem.Model;

public class GoalModel:ModelBase
{
    protected ICoordinate _location; 
    protected float _health;
    public   GoalModel(ICoordinate location)
    {
        Location = location;
        Health = 50;
    }
    public float Health
    {
        get => _health;
        set
        {
            if (_health == value) return;
            _health = value;
            OnPropertyChanged();
        }
    }
    public ICoordinate Location
    {
        get => _location;
        set
        {
            if (_location == value) return;
            _location = value;
            OnPropertyChanged();
        }
    }
}
