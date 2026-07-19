using System;
using UnityEngine;

public class ActionButtonsView : MonoBehaviour
{
    public event Action<bool> VisibleAllClicked;
    public event Action<bool> SelectionAllClicked;

    [SerializeField] private ToggleView selectionAll;
    [SerializeField] private ToggleView visibleAll;

    private void Awake()
    {
        selectionAll.Changed += SelectionAll_IsOn;
        visibleAll.Changed += VisibleAll_IsOn;
    }

    private void OnDestroy()
    {
        selectionAll.Changed -= SelectionAll_IsOn;
        visibleAll.Changed -= VisibleAll_IsOn;
    }

    private void VisibleAll_IsOn(bool isVisible)
    {
        VisibleAllClicked?.Invoke(isVisible);
    }

    private void SelectionAll_IsOn(bool isSelected)
    {
        SelectionAllClicked?.Invoke(isSelected);
    }
}
