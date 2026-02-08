using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game.Core;

public class ScreenView : MonoBehaviour
{
    public Enums.GameStage Type => _type;

    [SerializeField] private Enums.GameStage _type;
    [SerializeField] private CanvasGroup _canvasGroup;

    private IEventAggregator _eventAggregator;
    private float _alpha;


    public virtual ScreenController Construct(IEventAggregator eventAggregator)
    {
        return new ScreenController(this, eventAggregator);
    }

    public void DestroyScreenView()
    {
        Destroy(gameObject);
    }

    public void CloseScreen(Action callback = null)
    {
        if (!gameObject.activeInHierarchy) return;

        StopAllCoroutines();

        _alpha = 0;
        _canvasGroup.alpha = 0;

        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    public void OpenScreen(Action callback = null)
    {
        StopAllCoroutines();

        _alpha = 1;
        _canvasGroup.alpha = 1;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;

        gameObject.SetActive(true);
    }
}
