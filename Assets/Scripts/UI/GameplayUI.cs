using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayUI : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string skinSceneName = "Skin";
    [SerializeField] private string storeSceneName = "Store";

    // For the SKIN Button
    public void OpenSkinScene()
    {
        SceneManager.LoadScene(skinSceneName);
    }

    public void OpenStoreScene()
    {
        SceneManager.LoadScene(storeSceneName);
    }
}
