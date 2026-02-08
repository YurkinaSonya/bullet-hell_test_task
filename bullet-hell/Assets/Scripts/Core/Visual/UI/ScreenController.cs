using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game.Core;

public class ScreenController
{
    private ScreenView _view;
    private IEventAggregator _eventAggregator;


    public ScreenController(ScreenView view, IEventAggregator eventAggregator)
    {
        _view = view;
        _eventAggregator = eventAggregator;
    }

    public void Open() { }

    public void Close()
    {
        Dispose();

        if (_view == null)
        {
            return;
        }

        _view.CloseScreen();
    }

    public virtual void Dispose()
    {

    }
}
