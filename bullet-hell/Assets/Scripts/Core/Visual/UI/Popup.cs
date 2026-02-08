using UnityEngine;
using UnityEngine.UI;
using System;

public abstract class Popup : MonoBehaviour
{ 
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] protected Button _backButton;

    public void Initialize(Action backCallback)
    {
        _backButton.onClick.AddListener(() => backCallback?.Invoke());
    }

    public void Close(Action callback = null)
    {
        _canvasGroup.alpha = 1;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        callback?.Invoke();
        Destroy(gameObject);
    }
}
