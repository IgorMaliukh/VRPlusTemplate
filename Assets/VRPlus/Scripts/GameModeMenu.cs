using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeMenu : MonoBehaviour
{
    [SerializeField] private GameObject[] buttons;

    [SerializeField] private TextMeshProUGUI message;

    private static readonly string GameStartScene = "Scenes/SampleScene";

    private GameModeManager m_gameModeManager;
    
    private static bool s_gameStartsWithCommandLine;
    
    private static bool s_startVR;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnBeforeSceneLoadRuntimeMethod()
    {
        string[] args = Environment.GetCommandLineArgs();
        if (args.Length > 1 && !s_gameStartsWithCommandLine)
        {
            switch (args[1])
            {
                case "-vr":
                    s_gameStartsWithCommandLine = true;
                    s_startVR = true;
                    break;
                case "-standard":
                    s_gameStartsWithCommandLine = true;
                    SceneManager.LoadScene(GameStartScene);
                    break;
            }
        }
    }
    
    private void Start()
    {
        m_gameModeManager = GameModeManager.Instance;
        m_gameModeManager.onStartInitXR.AddListener(OnStartInitXR);
        m_gameModeManager.onFinishInitXR.AddListener(OnFinishInitXR);
        if (s_startVR)
        {
            s_startVR = false;
            StartVRGame();
        }
        else
        {
            message.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        m_gameModeManager.onStartInitXR.RemoveListener(OnStartInitXR);
        m_gameModeManager.onFinishInitXR.RemoveListener(OnFinishInitXR);
    }
    
        
    public void StartVRGame()
    {
        m_gameModeManager.SetMode(GameModeManager.GameModeType.XR);
        m_gameModeManager.StartXR();
    }

    public void StartStandardGame()
    {
        m_gameModeManager.SetMode(GameModeManager.GameModeType.Standard);
        SceneManager.LoadScene(GameStartScene);
    }

    private void OnStartInitXR()
    {
        SetButtonsActive(false);
        message.text = "Start VR Initialization...";
        message.gameObject.SetActive(true);
    }

    private void OnFinishInitXR(GameModeManager.XRInitStateType xrState)
    {
        if (xrState == GameModeManager.XRInitStateType.Failed)
        {
            SetButtonsActive(true);
            message.text = "VR initialization failed. Please check your VR device connection and settings, then try again. Alternatively, select a different game mode.";
            message.gameObject.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(GameStartScene);
        }
    }

    private void SetButtonsActive(bool active)
    {
        foreach (var button in buttons)
        {
            button.SetActive(active);
        }
    }
}
