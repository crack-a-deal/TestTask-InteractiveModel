using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuView : MonoBehaviour
{
    public event Action ToggleClicked;
    [SerializeField] private Button menuButton;

    [SerializeField] private RectTransform panel;
    [SerializeField] private float duration;
    [SerializeField] private Ease ease;

    private Tween _slideTween;
    private Vector2 _openedPosition;
    private Vector2 _closedPosition;

    private void Awake()
    {
        menuButton.onClick.AddListener(() =>
        {
            ToggleClicked?.Invoke();
        });

        _openedPosition = panel.anchoredPosition;
        _closedPosition = new Vector2(-panel.rect.width, _openedPosition.y);

        panel.anchoredPosition = _openedPosition;

        _slideTween = panel
            .DOAnchorPos(_closedPosition, duration)
            .SetEase(ease)
            .SetAutoKill(false)
            .Pause();
    }

    public void SetOpened(bool opened)
    {
        if (opened)
        {
            _slideTween.PlayBackwards();
        }
        else
        {
            _slideTween.PlayForward();
        }
    }

    private void OnDestroy()
    {
        _slideTween.Kill();
    }
}
