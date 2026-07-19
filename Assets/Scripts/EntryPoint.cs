using System;
using System.Collections.Generic;
using UnityEngine;

public class EntryPoint : MonoBehaviour
{
    [Header("Services")]
    [SerializeField] private SceneShapesRegistry registry;

    [Header("UI")]
    [SerializeField] private MenuView menuView;
    [SerializeField] private TransparencySelectorView transparencySelectorView;
    [SerializeField] private ActionButtonsView actionButtonsView;
    [SerializeField] private ShapesListView shapesListView;


    private List<IDisposable> _presenters;

    private void Awake()
    {
        Initialize();
    }

    private void OnDestroy()
    {
        foreach (var item in _presenters)
        {
            item.Dispose();
        }
    }

    private void Initialize()
    {
        SelectionService selectionService = new SelectionService();
        _presenters = new List<IDisposable>();

        MenuPresenter menuPresenter = new MenuPresenter(menuView);
        _presenters.Add(menuPresenter);

        TransparencyPresenter transparencyPresenter = new TransparencyPresenter(transparencySelectorView, selectionService);
        _presenters.Add(transparencyPresenter);

        ActionButtonsPresenter actionButtonsPresenter = new ActionButtonsPresenter(actionButtonsView, selectionService, registry);
        _presenters.Add(actionButtonsPresenter);

        ShapesListPresenter shapesListPresenter = new ShapesListPresenter(shapesListView, registry, selectionService);
        _presenters.Add(shapesListPresenter);
    }
}
