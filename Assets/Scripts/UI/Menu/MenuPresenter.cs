using System;

public class MenuPresenter : IDisposable
{
    private readonly MenuView _view;

    private bool opened = true;

    public MenuPresenter(MenuView view)
    {
        _view = view;
        _view.ToggleClicked += Toggle;
    }

    public void Dispose()
    {
        _view.ToggleClicked -= Toggle;
    }

    private void Toggle()
    {
        opened = !opened;

        _view.SetOpened(opened);
    }
}
