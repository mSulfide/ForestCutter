using UnityEngine;

public class ShopBuilding : MonoBehaviour
{
    private UIWindowManager _windowManager;

    public void OpenShopMenu()
    {
        ShopWindow shopWindow = _windowManager.GetComponentInChildren<ShopWindow>();
        _windowManager.OpenWindow(shopWindow);
    }

    private void Start()
    {
        _windowManager = Context.GetUIWindowManager();
    }
}
