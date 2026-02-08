using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game.Core;
using static Game.Core.Events.EventsProvider;

public class PopupController : MonoBehaviour
{  
    [SerializeField] private CanvasGroup _popupCanvas;
    [SerializeField] protected Button _backBGButton;
    [SerializeField] private List<PopupSlotData> _popups;
    private List<Popup> _popupLayouts = new List<Popup>();
    private Queue<Popup> _popupQueue = new Queue<Popup>();
    private IEventAggregator _eventAggregator;


    public void Initialize(IEventAggregator eventAggregator)
    {
        _eventAggregator = eventAggregator;
        _backBGButton.onClick.AddListener(() => CloseAllPopups(new CloseAllPopupsEvent()));
        _eventAggregator.Subscribe<CloseAllPopupsEvent>(CloseAllPopups);
    }

    public Popup GetPopup(Enums.PopupType type) 
    {
        if (_popupLayouts.Count == 0)
        {
            ShowPopupContainer();
        }

        Popup itemPopup = Object.Instantiate(GetPopupByType(type), _popupCanvas.gameObject.transform);

        itemPopup.Initialize(Back);

        _popupLayouts.Add(itemPopup);
        _popupQueue.Enqueue(itemPopup);

        return itemPopup;
    }


    private Popup GetPopupByType(Enums.PopupType type)
    {
        foreach(PopupSlotData popup in _popups)
        {
            if (popup.PopupType == type)
            {
                return popup.Popup;
            }
        }

        return null;
    } 

    private void Back()
    {
        if (_popupLayouts == null) 
        {
            HidePopupContainer();
            return;
        }
        if (_popupLayouts.Count == 0)
        {
            HidePopupContainer();
            return;
        }
        _popupLayouts[_popupLayouts.Count - 1].Close();

        _popupLayouts.Remove(_popupLayouts[_popupLayouts.Count - 1]);
        

        if (_popupLayouts.Count == 0)
        {
            HidePopupContainer();
            return;
        }
        
    } 

    public void CloseAllPopups(CloseAllPopupsEvent popupsEvent)
    {
        foreach(Popup popup in _popupLayouts)
        {
            popup.Close();
        }
        _popupLayouts.Clear();
        HidePopupContainer();
    }
    public void ShowPopupContainer()
    {
        _eventAggregator.Publish(new ChangeBlurEvent(true));
        _popupCanvas.alpha = 1;
        _popupCanvas.interactable = true;
        _popupCanvas.blocksRaycasts = true;
    }

    public void HidePopupContainer()
    {
        _eventAggregator.Publish(new ChangeBlurEvent(false));
        _popupCanvas.alpha = 0;
        _popupCanvas.interactable = false;
        _popupCanvas.blocksRaycasts = false;
    }
}


[System.Serializable] 
public class PopupSlotData 
{
    public Popup Popup;
    public Enums.PopupType PopupType; 
}
