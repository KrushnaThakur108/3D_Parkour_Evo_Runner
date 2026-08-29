using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelPanel; // Level Selection Panel
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject quitConfirmationPanel;

    // Keeping the track of where Settings was opened from. (From main menu or from the pause panel)
    private bool settingsOpenedFromPause = false;

    // Keeping track of where Quit Confirmation was opened from. (From main menu or from the pause panel)
    private bool quitOpenedFromPause = false;

    // Keeping track of where Level Selection was opened from.
    private bool levelSelectionOpenedFromPause = false;

    private LevelManager levelManager;


    private void Start()
    {
        levelManager = GetComponent<LevelManager>();
    }


    // Function to show the Main Menu
    public void ShowMainMenu()
    {
        levelManager.UnloadGamePlayScene();

        mainMenuPanel.SetActive(true);

        levelPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time.timeScale = 1.0f;
    }


    //Function to show the level Selection Pannel
    public void OpenLevelSelection()
    {
        levelSelectionOpenedFromPause = false;

        levelPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void OpenLevelSelectionFromPause()
    {
        levelSelectionOpenedFromPause = true;

        levelPanel.SetActive(true);

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time.timeScale = 0f;
    }


    // Coming back from the level selection panel
    public void BackFromLevelSelection()
    {
        levelPanel.SetActive(false);

        if (levelSelectionOpenedFromPause)
        {
            // Return to Pause Menu
            pausePanel.SetActive(true);
            gameplayPanel.SetActive(true);

            Time.timeScale = 0f;
        }
        else
        {
            // Return to Main Menu
            mainMenuPanel.SetActive(true);

            Time.timeScale = 1f;
        }
    }



    // Function to show the Setting panel , opened from the main menu
    public void OpenSettings()
    {   
        settingsOpenedFromPause = false;

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);
    }

    // Function to open Settings from the Pause Menu
    public void OpenSettingsFromPause()
    {
        settingsOpenedFromPause = true;

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);

        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);
    }


    // Comming back from the Settings panel
    public void BackFromSettings()
    {
        settingsPanel.SetActive(false);

        // If Setting was opened from Pause,
        // return to Pause menu
        if(settingsOpenedFromPause)
        {
            pausePanel.SetActive(true);
            gameplayPanel.SetActive(true);  

            Time.timeScale = 0f;    // every thing is freez when the timScale = 0f
        }
        else
        {
            // Otherwise return it to the Main Menu.
            mainMenuPanel.SetActive(true);

            Time.timeScale = 1f;    // the game return to its normal when the timescale = 1f
        }
    }


    // Sowing the Game Play tab
    public void ShowGameplay()
    {
        mainMenuPanel.SetActive(false);
        levelPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(true);

        pausePanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time .timeScale = 1.0f;
    }


    // Pause panel game function 
    public void OpenPause()
    {
        gameplayPanel.SetActive(true);
        pausePanel.SetActive(true);

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time.timeScale = 0f;    // pause opened
    }


    // To Resume the Game Pause Panel to Gameplay Panel
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        gameplayPanel.SetActive(true);

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        quitConfirmationPanel.SetActive(false);

        Time.timeScale = 1f;    // Time.timeScale is used to control the speed of the game, here it is normal; 
    }

    
    // the Quit conformition code it will open the Quit Option tab
    // The Quit is opened from the Main Menu
    public void OpenQuitConfirmation()
    {
        quitOpenedFromPause = false;    // Quit is NOT opened from the pause menu

        quitConfirmationPanel.SetActive(true);

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    //Quit opened from Pause Menu
    public void OpenQuitConfirmationFromPause()
    {
        quitOpenedFromPause = true;     // Quit is opened from the pause menu

        quitConfirmationPanel.SetActive(true);

        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        gameplayPanel.SetActive(false);
        pausePanel.SetActive(false);

        Time.timeScale = 0f;
    }


    // Check if the Quit is cancel, if pressed NO -> return back to the game
    public void CancelQuit()
    {
        quitConfirmationPanel.SetActive(false);

        // If Quit was Opened from Pause,
        // return to Pause menu.
        if (quitOpenedFromPause)
        {
            pausePanel.SetActive(true);
            gameplayPanel.SetActive(true);

            Time.timeScale = 0f;
        }
        else
        {
            // Otherwise return to the Main Menu
            mainMenuPanel.SetActive(true);

            Time.timeScale = 1f;
        }
    }


    // Check if the Quit is confirm, if pressed YES -> Quit the Game
    public void ConfirmQuit()
    {
        Application.Quit(); // Close the Application
    }
    

}
