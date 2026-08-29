using UnityEngine;
using UnityEngine.EventSystems;

public class GameplayStartUI : MonoBehaviour
{
    [Header("Gameplay UI")]
    [SerializeField] private GameObject skinButton;
    [SerializeField] private GameObject storeButton;

    public static GameplayStartUI Instance;

    public bool gameplayStarted = false;


    private void Awake()
    {
        Instance = this;
    }
    public void StartGameplay()
    {
        if (gameplayStarted)
            return;

        gameplayStarted = true;
        Debug.Log("game start ui");


        // Hiding the Skin Button and Store Button
        skinButton.SetActive(false);
        storeButton.SetActive(false);

 
    }

    public void ResetGameplayStart()
    {
        gameplayStarted = false;

        // Show these buttons again before the player starts
        skinButton.SetActive(true);
        storeButton.SetActive(true);

        Debug.Log("Gameplay start reset.");
    }



    //private void Update()
    //{   
    //    // Gameplay has already started.
    //    if (gameplayStarted)
    //        return;

    //    // For Mouse input 
    //    if (Input.GetMouseButtonDown(0))
    //    {
    //        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
    //        {
    //            return;
    //        }

    //        StartGameplay();
    //        return;
    //    }

    //    // For the Mobile touch Input
    //    if (Input.touchCount > 0)
    //    {
    //        Touch touch = Input.GetTouch(0);

    //        if (touch.phase == TouchPhase.Began)
    //        {
    //            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
    //            {
    //                return;
    //            }

    //            StartGameplay();
    //        }
    //    }

    //    //CheckForGameplayInput();
    //}

    //private void CheckForGameplayInput()
    //{
    //    // Mouse Inputr for Unity Editor Testing
    //    if(Input.GetMouseButton(0))
    //    {
    //        // Don't start the game if the player or the mouse clicked an UI element or Button.
    //        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
    //        {
    //            return;
    //        }

    //        StartGameplay();
    //        return;
    //    }

    //    // Touch or fingure input for the Moblie 
    //    if(Input.touchCount > 0)
    //    {
    //        Touch touch = Input.GetTouch(0);

    //        if(touch.phase == TouchPhase.Began)
    //        {
    //            // Don't start the game if the touch is on UI.
    //            if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
    //            {
    //                return;
    //            }

    //            StartGameplay();
    //        }
    //    }
    //}

}