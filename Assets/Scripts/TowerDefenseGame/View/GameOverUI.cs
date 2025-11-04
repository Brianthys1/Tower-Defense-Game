using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameOverUI : MonoBehaviour
{
    public event EventHandler NewGameClicked;
    public event EventHandler MenuClicked;
    public event EventHandler ReplayClicked;
    UIDocument _document;
    void Awake()
    {
        _document = GetComponent<UIDocument>();
        Button newGameBtn = _document.rootVisualElement.Q<Button>("NewGameButton");
        newGameBtn.clicked += NewGameBtn_clicked;
        Button menuBtn = _document.rootVisualElement.Q<Button>("MenuButton");
        menuBtn.clicked += MenuBtn_clicked;
        Button replayBtn = _document.rootVisualElement.Q<Button>("ReplayButton");
        replayBtn.clicked += ReplayBtn_clicked;
        Hide();
    }
    private void NewGameBtn_clicked()
    {
        NewGameClicked?.Invoke(this, EventArgs.Empty);
    }
    private void MenuBtn_clicked()
    {
        MenuClicked?.Invoke(this, EventArgs.Empty);
    }
    private void ReplayBtn_clicked()
    {
        ReplayClicked?.Invoke(this, EventArgs.Empty);
    }
    public void Show()
    {
        _document.rootVisualElement.style.display = DisplayStyle.Flex;
    }
    public void Hide()
    {
        _document.rootVisualElement.style.display = DisplayStyle.None;
    }
}
