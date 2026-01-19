using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{ 
    [SerializeField] private GameObject StartButton;
    [SerializeField] private GameObject OptionsButton;

    public GameObject optionsScreen;


    private void Start()
    {
        MusicManager.Instance.PlayMusic("Main Menu");
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Main Scene");
        MusicManager.Instance.PlayMusic("Game");
    }

    public void OpenOptions()
    {
        optionsScreen.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsScreen.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();

    }
}

