using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public GameObject OptionsScreen;
    GameObject Optionsholder;
    public bool OptionsIsOpen;
    public void Return()
    {
        Debug.Log("Return");
        this.transform.parent.gameObject.SetActive(false);
    }
    public void Options()
    {
        Debug.Log("Optons");
        OptionsIsOpen = true;
        Optionsholder =  Instantiate(OptionsScreen, this.transform.parent.transform);
        Optionsholder.GetComponent<OptionsUI>().menuUI = this;
    }
    public void CloseOptions()
    {
        Optionsholder.GetComponent<OptionsUI>().Return();
    }
    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
