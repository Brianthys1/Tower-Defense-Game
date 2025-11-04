using Assets.Scripts.TowerDefenseGame.Model;
using Assets.Scripts.TowerDefenseGame.Presenter;
using System.ComponentModel;
using UnityEngine;

public class RoadBlockPresenter : PresenterBase<RoadBlockModel>
{
    private ICoordinateConverter _coordinateConverter;

    public void SetModel(RoadBlockModel model, ICoordinateConverter coordinateConverter)
    {
        _coordinateConverter = coordinateConverter;
        model.PropertyChanged += HandlePropertyChanged;
        model.IsActive = true;
        model.IsSpawned = true;
        Model = model;
        transform.localPosition = _coordinateConverter.ConvertCoordinateToVector3(Model.Position);
    }
    public void Update()
    {
    }

  
    protected override void HandlePropertyChanged(object sender, PropertyChangedEventArgs e)
    {
    }
}
