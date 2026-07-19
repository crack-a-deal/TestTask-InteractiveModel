using System;

public class ShapeItemPresenter : IDisposable
{
    private readonly ShapeItemView _view;
    private readonly Shape _objectModel;
    private readonly SelectionService _selectionService;

    public ShapeItemPresenter(ShapeItemView view, Shape objectModel, SelectionService selectionService)
    {
        _view = view;
        _objectModel = objectModel;
        _selectionService = selectionService;

        _objectModel.VisibleChanged += ObjectModel_VisibleChanged;
        _objectModel.TransparencyChanged += ObjectModel_TransparencyChanged;
        _view.SelectionCliked += View_SelectionCliked;
        _view.VisibleClicked += View_VisibleClicked;

        _selectionService.SelectionChanged += SelectionService_SelectionChanged;
    }

    public void Dispose()
    {
        _objectModel.VisibleChanged -= ObjectModel_VisibleChanged;
        _objectModel.TransparencyChanged -= ObjectModel_TransparencyChanged;
        _view.SelectionCliked -= View_SelectionCliked;
        _view.VisibleClicked -= View_VisibleClicked;

        _selectionService.SelectionChanged -= SelectionService_SelectionChanged;
    }

    private void ObjectModel_TransparencyChanged(float alpha)
    {
        bool isOn = alpha > 0;
        _view.SetVisibleToggle(isOn);
        _view.SetOutline(isOn);
    }

    private void ObjectModel_VisibleChanged(bool isVisible)
    {
        _view.SetVisibleToggle(isVisible);
    }

    private void View_SelectionCliked(ShapeItemView view, bool isSelected)
    {
        _view.SetOutline(isSelected);
        _objectModel.SetOutline(isSelected);
    }

    private void View_VisibleClicked(ShapeItemView view, bool isVisible)
    {
        _objectModel.SetVisible(isVisible);
    }

    private void SelectionService_SelectionChanged()
    {
        bool isSelected = _selectionService.IsSelected(_objectModel);

        _view.SetOutline(isSelected);
        _objectModel.SetOutline(isSelected);
        _view.SetSelectionToggle(isSelected);
    }
}