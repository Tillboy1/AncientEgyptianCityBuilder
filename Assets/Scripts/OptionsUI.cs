using UnityEngine;

public class OptionsUI : MonoBehaviour
{
    public MenuUI menuUI;
    public void Return()
    {
        menuUI.OptionsIsOpen = false;
        Destroy(gameObject);
    }
}