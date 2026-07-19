using System;
using System.Collections.Generic;

public class TransparencyPresenter : IDisposable
{
    private readonly TransparencySelectorView _view;
    private readonly SelectionService _selectionService;

    private readonly Dictionary<TransparencyLevel, float> _levels = new()
    {
        { TransparencyLevel.Level100, 1f },
        { TransparencyLevel.Level75, 0.75f },
        { TransparencyLevel.Level50, 0.5f },
        { TransparencyLevel.Level25, 0.25f },
        { TransparencyLevel.Level10, 0.1f }
    };

    public TransparencyPresenter(TransparencySelectorView view, SelectionService selectionService)
    {
        _view = view;
        _selectionService = selectionService;

        _view.Selected += View_Selected;
    }

    public void Dispose()
    {
        _view.Selected -= View_Selected;
    }

    private void View_Selected(TransparencyLevel level)
    {
        foreach (var item in _selectionService.Selected)
        {
            item.SetTransparency(_levels[level]);
        }
    }
}
