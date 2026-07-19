using System;
using System.Collections.Generic;

public class ShapesListPresenter : IDisposable
{
    private readonly SceneShapesRegistry _registry;
    private readonly ShapesListView _view;
    private readonly SelectionService _selectionService;

    private Dictionary<ShapeItemView, Shape> keyValuePairs;

    public ShapesListPresenter(ShapesListView view, SceneShapesRegistry registry, SelectionService selectionService)
    {
        _registry = registry;
        _view = view;
        _selectionService = selectionService;

        keyValuePairs = new Dictionary<ShapeItemView, Shape>();
        _view.Build(_registry.Shapes);

        for (int i = 0; i < _registry.Shapes.Count; i++)
        {
            Shape itemData = _registry.Shapes[i];
            ShapeItemView itemView = _view.Items[i];
            ShapeItemPresenter itemPresenter = new ShapeItemPresenter(itemView, itemData, _selectionService);
            keyValuePairs.Add(itemView, itemData);
        }

        _view.ItemVisibleChanged += View_OnItemVisibleChanged;
        _view.ItemSelectionChanged += View_OnItemSelectionChanged;
    }

    public void Dispose()
    {
        _view.ItemVisibleChanged -= View_OnItemVisibleChanged;
        _view.ItemSelectionChanged -= View_OnItemSelectionChanged;
    }

    private void View_OnItemVisibleChanged(ShapeItemView view, bool isVisible)
    {
        keyValuePairs[view].SetVisible(isVisible);
        //_objectController.SetVisible(keyValuePairs[view], isVisible);
    }

    private void View_OnItemSelectionChanged(ShapeItemView view, bool isSelected)
    {
        _selectionService.SetSelected(keyValuePairs[view], isSelected);
    }
}
