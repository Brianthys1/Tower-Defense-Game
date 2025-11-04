
using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HUD : MonoBehaviour
{
    UIDocument _document;
    Label _goalHealthLabel;
    Label _enemiesAliveLabel;
    Label _totalEnemyHealthLabel;
    Label _timeLabel;
    void Awake()
    {
        _document = GetComponent<UIDocument>();
        _goalHealthLabel = _document.rootVisualElement.Q<Label>("GoalHealth");
        _enemiesAliveLabel = _document.rootVisualElement.Q<Label>("EnemiesAlive");
        _totalEnemyHealthLabel = _document.rootVisualElement.Q<Label>("TotalEnemyHealth");
        _timeLabel = _document.rootVisualElement.Q<Label>("Time");
    }
    public void Show()
    {
        _document.rootVisualElement.style.display = DisplayStyle.Flex;
    }
    public void Hide()
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
    }
    public void UpdateText(string enemiesAlive, string goalHealth, string totalEnemyHealth, string time)
    {
       
        if (_enemiesAliveLabel != null)
        {
            _enemiesAliveLabel.text = enemiesAlive;
        }
        if (_goalHealthLabel != null)
        {
            _goalHealthLabel.text = goalHealth;
        }
        if(_totalEnemyHealthLabel != null)
        {
            _totalEnemyHealthLabel.text = totalEnemyHealth;
        }
        if (time != null)
        {
            _timeLabel.text = time;
        }
    }
}
