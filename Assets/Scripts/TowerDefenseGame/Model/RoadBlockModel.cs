

using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;
using System.Collections.Generic;
using System;

public class RoadBlockModel:ModelBase
{
    protected ICoordinate _position;
    protected bool _isActive;
    public event EventHandler<EventArgs> PathChanged;
    public RoadBlockModel(ICoordinate position)
    {
        _position = position;
    }
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive != value) return;
            _isActive = value;
            OnPropertyChanged();
        }
    }
    public ICoordinate Position
    {
        get => _position;
        set
        {
            if (_position == value) return;//! makes sure the event doesnt get fired when the same
            _position = value;
            OnPropertyChanged();
        }
    }
    public void ChangePath()
    {
        OnPathChanged();
    }
    protected virtual void OnPathChanged()
    {
        PathChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsSpawned { get; set; }
}
