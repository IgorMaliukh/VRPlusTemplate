#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Management;

public class GameModeManager : MonoBehaviour
{
    public enum GameModeType
    {
        Editor = 0,
        XR = 1,
        Standard = 2
    }
    
    public enum XRInitStateType
    {
        NotStarted = 0,
        InProgress = 1,
        Failed = 2,
        Success = 3
    }

    public const string UseXRModePrefKey = "UseXRGameMode";

    private static GameModeManager s_instance;

    public static GameModeManager Instance => s_instance;

    public bool XRMode { get; private set; }
    
    public CharacterManager CharacterPrefab => XRMode ? characterXRPrefab : characterStandardPrefab;

    public UnityEvent onStartInitXR;
    
    public UnityEvent<XRInitStateType> onFinishInitXR;

    [SerializeField] private CharacterManager characterStandardPrefab;
    
    [SerializeField] private CharacterManager characterXRPrefab;

    private XRInitStateType m_xrInitState = XRInitStateType.NotStarted;

    private void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetMode(GameModeType gameModeType)
    {
        switch (gameModeType)
        {
#if UNITY_EDITOR
            case GameModeType.Editor:
                XRMode = EditorPrefs.GetBool(UseXRModePrefKey);
                break;
#endif
            case GameModeType.XR:
                XRMode = true;
                break;
            case GameModeType.Standard:
            default:
                XRMode = false;
                break;
        }

        if (m_xrInitState == XRInitStateType.Failed)
        {
            m_xrInitState = XRInitStateType.NotStarted;
        }
    }

    public void StartXR()
    {
        if (XRMode && m_xrInitState == XRInitStateType.NotStarted)
        {
            m_xrInitState = XRInitStateType.InProgress;
            onStartInitXR.Invoke();
            StartCoroutine(StartXRAsync());
        }
    }

    private IEnumerator StartXRAsync()
    {
        yield return XRGeneralSettings.Instance.Manager.InitializeLoader();
        if (XRGeneralSettings.Instance.Manager.activeLoader == null)
        {
            Debug.LogError("Initializing XR Failed. Check Editor or Player log for details.");
            m_xrInitState = XRInitStateType.Failed;
        }
        else
        {
            Debug.Log("Starting XR...");
            XRGeneralSettings.Instance.Manager.StartSubsystems();
            m_xrInitState = XRInitStateType.Success;
        }
        onFinishInitXR.Invoke(m_xrInitState);
    }

    public void StopXR()
    {
        if (!XRMode || m_xrInitState != XRInitStateType.Success)
        {
            return;
        }
        
        Debug.Log("Stopping XR...");
        XRGeneralSettings.Instance.Manager.StopSubsystems();
        XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        m_xrInitState = XRInitStateType.NotStarted;
        Debug.Log("XR stopped completely.");
    }
    
    void OnApplicationQuit()
    {
        StopXR();
    }
}