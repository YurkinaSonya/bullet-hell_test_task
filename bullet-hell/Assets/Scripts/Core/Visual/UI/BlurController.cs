using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Rendering;
using static Game.Core.Events.EventsProvider;

public class BlurController : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private CustomPassVolume _sceneBlur;

    private IEventAggregator _eventAggregator;

    public void Initialize(IEventAggregator eventAggregator)
    {
        _eventAggregator = eventAggregator;

        _sceneBlur.targetCamera = Camera.main;

        _eventAggregator.Subscribe<ChangeBlurEvent>(ChangeBlur);
        _eventAggregator.Publish(new ChangeBlurEvent(false));
    }

    public void ChangeBlur(ChangeBlurEvent blurEvent)
    {
        if (_sceneBlur.targetCamera == null)
        {
            _sceneBlur.targetCamera = Camera.main;
        }
        _sceneBlur.gameObject.SetActive(blurEvent.IsActive);
        if (blurEvent.IsActive)
        {
            _canvas.renderMode = RenderMode.ScreenSpaceCamera;
            _canvas.worldCamera = Camera.main;
            _canvas.planeDistance = 1f;
        }
        else
        {
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
    }
}
