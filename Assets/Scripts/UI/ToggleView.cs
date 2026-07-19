using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleView : MonoBehaviour, IPointerClickHandler
{
    public event Action<bool> Changed;

    [SerializeField] private Image border;
    [SerializeField] private Image background;
    [SerializeField] private Image checkmark;

    [SerializeField] private bool isOn;

    private bool _isOn;
    public bool IsOn
    {
        get
        {
            return _isOn;
        }
        set
        {
            _isOn = value;
            OnClick();
        }
    }

    private void Awake()
    {
        _isOn = isOn;

        border.gameObject.SetActive(!_isOn);
        background.gameObject.SetActive(_isOn);
        checkmark.gameObject.SetActive(_isOn);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick();
    }

    public void SetValue(bool value)
    {
        if (_isOn == value)
            return;

        _isOn = value;

        Refresh();

        Changed?.Invoke(_isOn);
    }

    public void SetValueWithoutNotify(bool value)
    {
        if (_isOn == value)
            return;

        _isOn = value;

        Refresh();
    }

    private void Refresh()
    {
        border.gameObject.SetActive(!_isOn);
        background.gameObject.SetActive(_isOn);
        checkmark.gameObject.SetActive(_isOn);
    }

    private void OnClick()
    {
        SetValue(!_isOn);
    }
}
