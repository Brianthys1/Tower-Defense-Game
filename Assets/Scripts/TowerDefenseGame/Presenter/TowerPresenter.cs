using Assets.Scripts.TowerDefenseGame.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.TowerDefenseGame.Presenter
{
    public class TowerPresenter:PresenterBase<TowerModel>
    {
        public GameObject TowerAttackVizualizerPrefab;
        private ICoordinateConverter _coordinateConverter;
        private float _attackTimer = 0;
        private float _attackTimerMax = 2;

        public void SetModel(TowerModel model, ICoordinateConverter coordinateConverter, GameObject towerAttackVizualizerPrefab)
        {
            TowerAttackVizualizerPrefab = towerAttackVizualizerPrefab;
            _coordinateConverter = coordinateConverter;
            model.PropertyChanged += HandlePropertyChanged;
            model.IsActive = true;
            model.IsSpawned = true;
            Model = model;
            transform.localPosition = _coordinateConverter.ConvertCoordinateToVector3(Model.Position);
            TowerAttackVizualizerPrefab = Instantiate(TowerAttackVizualizerPrefab, transform);
            TowerAttackVizualizerPrefab.SetActive(false);
        }
        public void Update()
        {
            _attackTimer += Time.deltaTime;
            if (_attackTimer > _attackTimerMax)
            {
                Model.TowerAttack();
                StartCoroutine(ShowTowerAttackVisualizer(this));
                _attackTimer = 0;
            }
        }
       
        private IEnumerator ShowTowerAttackVisualizer(TowerPresenter presenter)
        {
            presenter.TowerAttackVizualizerPrefab.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            presenter.TowerAttackVizualizerPrefab.SetActive(false);
        }
        protected override void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Model.IsActive))
            {
                TowerModel enemyModel = (TowerModel)sender;
               // Destroy(this); 
            }
        }
    }
}
