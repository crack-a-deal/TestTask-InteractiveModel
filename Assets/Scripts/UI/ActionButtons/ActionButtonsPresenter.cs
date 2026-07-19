using System;

public class ActionButtonsPresenter : IDisposable
{
    private readonly ActionButtonsView _view;
    private readonly SelectionService _selectionService;
    private readonly SceneShapesRegistry _registry;

    public ActionButtonsPresenter(ActionButtonsView view, SelectionService selectionService, SceneShapesRegistry registry)
    {
        _view = view;
        _selectionService = selectionService;
        _registry = registry;

        _view.VisibleAllClicked += OnVisibleAllClicked;
        _view.SelectionAllClicked += OnSelectionAllClicked;
    }

    public void Dispose()
    {
        _view.VisibleAllClicked -= OnVisibleAllClicked;
        _view.SelectionAllClicked -= OnSelectionAllClicked;
    }

    private void OnVisibleAllClicked(bool isVisible)
    {
        foreach (var item in _registry.Shapes)
        {
            item.SetVisible(isVisible);
        }
    }

    private void OnSelectionAllClicked(bool isSelected)
    {
        if (isSelected)
        {
            _selectionService.SelectAll(_registry.Shapes);
        }
        else
        {
            _selectionService.Clear();
        }
    }
}