using System;
using UnityEngine;

public class UIWindow : MonoBehaviour
{
    private static readonly int OpenedHash = Animator.StringToHash("opened");

    public event Action CloseRequested;

    protected void RequestClose() => CloseRequested?.Invoke();

    public virtual void OnOpen() => GetComponent<Animator>()?.SetBool(OpenedHash, true);

    public virtual void OnClose() => GetComponent<Animator>()?.SetBool(OpenedHash, false);

    public virtual void Submit() { }

    public virtual void Cancel() => RequestClose();
}