using MapSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.TowerDefenseGame.Model
{
    public class TowerModel:ModelBase
    {
        protected ICoordinate _position;
        protected bool _isActive;
        public List<ICoordinate> TowerRange;
        public event EventHandler<TowerEventArgs> TowerAttacked;
        public TowerModel(ICoordinate position)
        {
            _position = position;
            TowerRange = position.GetNeighbours();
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
        public void TowerAttack()
        {
            OnTowerAttacked();
        }
        protected virtual void OnTowerAttacked()
        {
            TowerAttacked?.Invoke(this,new TowerEventArgs(this));
        }

        public bool IsSpawned { get; set; }
    }
}
