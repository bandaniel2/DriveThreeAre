using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    private const string Menu = "Menu";
    private const string Game = "Game";
    private const string Shop = "Shop";
    private const string Skins = "Skins";
    private const string Options = "Options";
    
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(Menu);
    }
    public void LoadGame()
    {
        SceneManager.LoadScene(Game);
    }
    public void LoadShop()
    {
        SceneManager.LoadScene(Shop);
    }
    public void LoadSkins()
    {
        SceneManager.LoadScene(Skins);
    }
    public void LoadOptions()
    {
        SceneManager.LoadScene(Options);
    }
}
