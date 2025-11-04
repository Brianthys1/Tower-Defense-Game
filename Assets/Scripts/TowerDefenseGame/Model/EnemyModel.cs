using Assets.Scripts.PathFinding;
using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;

public class EnemyModel:ModelBase
{
    protected HexPosition _position;
    protected HexPosition _nextPosition;
    protected ICoordinate _currentTile;
    protected ICoordinate _nextTile;
    protected float _health;
    public bool IsAttacking=false;

    public event EventHandler<EnemyEventArgs> EnemyAttacked;
    public CellModel End { get;  set; }
    public List<ICoordinate> Path { get; set; }
    public EnemyModel(ICoordinate currentTile)
    {
        CurrentTile = currentTile;
        Health = 10;
    }
    public float Health
    {
        get => _health;
        set
        {
            if (_health == value) return;
            _health = value;
            OnPropertyChanged(nameof(Health));
        }
    }
    public ICoordinate CurrentTile
    {
        get => _currentTile;
        set
        {
            if (_currentTile == value) return;
            _currentTile = value;
            OnPropertyChanged();
        }
    }

    public ICoordinate NextTile 
    {
        get => _nextTile;
        set
        {
            if (_nextTile == value) return;
            _nextTile = value;
            OnPropertyChanged();
        }
    }

    public void Move()
    {
        if (Path != null && Path.Count != 1&&Path.Count !=0)
        {
            CurrentTile = Path.First();
            NextTile = Path[1];
            Path.RemoveAt(0);
        }
    }
    public HexPosition Position
    {
        get => _position;
        set
        {
            if (_position == value) return;//! makes sure the event doesnt get fired when the same
            _position = value;
            OnPropertyChanged();
        }
    }
    public void EnemyAttack()
    {
        OnEnemyAttacked();
    }
    protected virtual void OnEnemyAttacked()
    {
        EnemyAttacked?.Invoke(this, new EnemyEventArgs(this));
    }
    public bool IsAlive { get; set; }
    public bool IsSpawned { get; set; }
}
