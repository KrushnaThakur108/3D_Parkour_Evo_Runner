using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    [Header("Level Scenes")]
    [SerializeField] private string[] levelScenes;

    [Header("UI")]
    [SerializeField] private MainMenuUI mainMenuUI;

    public void Start()
    {
        Application.targetFrameRate = 60;
    }

    // Loading the Level , where the player currently is present
    public void LoadCurrentLevel()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        // Convert the level number to the array Index
        int levelIndex = currentLevel - 1;

        if(levelIndex < 0 || levelIndex >= levelScenes.Length)
        {
            Debug.LogWarning("Current level is outside the available level list.");
            return;
        }

        string sceneName = levelScenes[levelIndex];

        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive).completed += OnLevelLoaded;
    }
    public void UnloadGamePlayScene()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        // Convert the level number to the array Index
        int levelIndex = currentLevel - 1;

        if (levelIndex < 0 || levelIndex >= levelScenes.Length)
        {
            Debug.LogWarning("Current level is outside the available level list.");
            return;
        }

        string sceneName = levelScenes[levelIndex];
        SceneManager.UnloadSceneAsync(sceneName);

    }

    // Restart the levelthat the player is currently playing
    public void RestartCurrentLevel()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        int levelIndex = currentLevel - 1;

        if(levelIndex < 0 || levelIndex >= levelScenes.Length)
        {
            Debug.LogWarning("Current level is outside the available level list.");
            return;
        }

        string sceneName = levelScenes[levelIndex];

        // Unload the current gameplay scene first
        SceneManager.UnloadSceneAsync(sceneName).completed += (operation) =>
        {
            // Load the same level again
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive).completed += OnLevelLoaded;

        };

    }
    // It is Called when the Level has Fineshed loading
    private void OnLevelLoaded(AsyncOperation operation)
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        int levelIndex = currentLevel - 1;

        if(levelIndex >= 0 && levelIndex < levelScenes.Length)
        {
            Scene loadedScene = SceneManager.GetSceneByName(levelScenes[levelIndex]);

            if(loadedScene.IsValid())
            {
                SceneManager.SetActiveScene(loadedScene);
            }
        }

        mainMenuUI.ShowGameplay();
    }

    // To load the next Level
    public void LoadNextLevel()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);

        int nextLevel = currentLevel + 1;

        int nextLevelIndex = nextLevel - 1;

        if (nextLevelIndex < 0 || nextLevelIndex >= levelScenes.Length)
        {
            Debug.Log("No more Levels Available");
            return;
        }

        // Save the new current Level
        PlayerPrefs.SetInt("CurrentLevel", nextLevel);
        PlayerPrefs.Save();

        string currentSceneName = levelScenes[currentLevel - 1];

        // Unload the current gameplay scene first
        SceneManager.UnloadSceneAsync(currentSceneName).completed += (operation) =>
        {
            // Load next Level
            string nextSceneName = levelScenes[nextLevelIndex];

            SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive).completed += OnLevelLoaded;

        };
    }
}
