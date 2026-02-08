using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game.Core;
using static Game.Core.Events.EventsProvider;

public class UIController : MonoBehaviour
{
    public ScreenController CurrentScreen => _currentScreen;

    [Header ("UI components")]
    [SerializeField] private ScreenView[] _views;

    [Header ("other controllers")]
    [SerializeField] private PopupController popupController;
    [SerializeField] private BlurController blurController;

    private ScreenController _currentScreen;
    private ScreenView _currentView;
    private IEventAggregator _eventAggregator;

    public void Initialize(IEventAggregator eventAggregator)
    {
        _eventAggregator = eventAggregator;

        popupController.Initialize(eventAggregator);
        blurController.Initialize(eventAggregator);

        _eventAggregator.Subscribe<OpenScreenEvent>(OpenScreen);
        _eventAggregator.Publish(new OpenScreenEvent(Enums.GameStage.MainMenu));
    }

    public void OpenScreen(OpenScreenEvent screenEvent)
    {
        foreach (ScreenView view in _views)
        {
            if (view.Type == screenEvent.Stage)
            {
                CreateView(view);
            }
        }
    }

    private void CreateView(ScreenView view)
    {
        Clear();
        _eventAggregator.Publish(new CloseAllPopupsEvent());

        _currentView = Instantiate(view, transform);
        _currentScreen = _currentView.Construct(_eventAggregator);

    }

    public void Clear()
    {
        if (_currentScreen != null)
        {
            _currentScreen.Close();
        }
        _currentScreen = null;
    }
}
