using System;
using UnityEngine;

public class TransparencySelectorView : MonoBehaviour
{
    public event Action<TransparencyLevel> Selected;

    [SerializeField] private TransparencyButton[] buttons;

    private void Awake()
    {
        foreach (var item in buttons)
        {
            item.Button.onClick.AddListener(() => Selected?.Invoke(item.Level));
        }
    }

    private void OnDestroy()
    {
        foreach (var item in buttons)
        {
            item.Button.onClick.RemoveListener(() => Selected?.Invoke(item.Level));
        }
    }
}
