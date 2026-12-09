using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    static PauseController self;
    [SerializeField]
    Sprite[] PauseButtonSprites;
    [SerializeField]
    Button PauseButton;
    [SerializeField]
    GameObject pauseMenu;
    bool paused = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (self == null)
        {
            self = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void OnLevelWasLoaded(int level)
    {
        if (level == 0)
        {
            PauseButton.gameObject.SetActive(false);
        }
        else
        {
            PauseButton.gameObject.SetActive(true);
        }
    }
    public void TogglePause()
    {
        Debug.Log("toggle pause");
        switch (paused) 
        {
            case false:
                paused = true;
                Time.timeScale = 0f;
                PauseButton.GetComponent<Image>().sprite = PauseButtonSprites[1];
                pauseMenu.SetActive(true);
                break;
            case true:
                paused = false;
                Time.timeScale = 1f;
                PauseButton.GetComponent<Image>().sprite = PauseButtonSprites[0];
                pauseMenu.SetActive(false);
                break;
        
        }
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(sceneBuildIndex: 0);
        TogglePause();
    }


    public void DeletSave()
    {
        FindFirstObjectByType<GameSaveManager>().DeleteSave();
    }

}
