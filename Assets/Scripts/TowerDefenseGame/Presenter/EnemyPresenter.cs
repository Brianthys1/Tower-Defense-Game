using Assets.Scripts.TowerDefenseGame.Model;
using MapSystem.Model;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using UnityEngine;

public class EnemyPresenter:PresenterBase<EnemyModel>
{
    private ICoordinateConverter _coordinateConverter;
    private float _attackTimer=0;
    private float _attackTimerMax=1.5f;

    public void SetModel(EnemyModel model, ICoordinateConverter coordinateConverter)
    {
        _coordinateConverter = coordinateConverter;
        model.PropertyChanged += HandlePropertyChanged;
        model.IsAlive = true;
        model.IsSpawned = true;
        Model = model;
        transform.localPosition = _coordinateConverter.ConvertCoordinateToVector3(Model.CurrentTile);
    }
    public void Update()
    {
        _attackTimer += Time.deltaTime;
        if (_attackTimer > _attackTimerMax)
        {
            Model.EnemyAttack();
            if (Model.IsAttacking == true) GetComponent<Animator>().SetTrigger("Attack");
            _attackTimer = 0;
        }
    }

    protected override void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
    { 
        if (e.PropertyName == nameof(Model.NextTile))
        {
            StartCoroutine(MoveAnimation());
        }

    }
    IEnumerator MoveAnimation()
    {
        Vector3 startPosition = transform.position;
        Vector3 endPosition = _coordinateConverter.ConvertCoordinateToVector3(Model.NextTile);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            Vector3 pos = Vector3.Lerp(startPosition, endPosition, t);
            transform.position = pos;
            yield return null;
        }
        transform.position = endPosition;
        Model.CurrentTile = Model.NextTile;
    }
}
