using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameModeManager gameModeManagerPrefab;
    
    [SerializeField] private GameObject[] enableAfterInitGameObjects;
    
    private GameModeManager m_gameModeManager;
    
    private CharacterManager m_character;
    public CharacterManager Character => m_character;
    
    private static readonly string GameModeScene = "Scenes/GameModeScene";
    
    protected virtual void Awake()
    {
        if (GameModeManager.Instance == null)
        {
#if UNITY_EDITOR
            m_gameModeManager = Instantiate(gameModeManagerPrefab);
            m_gameModeManager.SetMode(GameModeManager.GameModeType.Editor);
#else
            var gameMode = GameModeManager.GameModeType.Editor;
            string[] args = Environment.GetCommandLineArgs();
            if (args.Length > 1)
            {
                gameMode = args[1] switch
                {
                    "-vr" => GameModeManager.GameModeType.XR,
                    "-standard" => GameModeManager.GameModeType.Standard,
                    _ => gameMode
                };
            }

            if (gameMode != GameModeManager.GameModeType.Editor)
            {
                m_gameModeManager = Instantiate(gameModeManagerPrefab);
                m_gameModeManager.SetMode(gameMode);
            }
            else
            {
                Debug.LogError("Game Mode is not initialized!");
            }
#endif
        }
        else
        {
            m_gameModeManager = GameModeManager.Instance;
        }
        
        if (m_gameModeManager != null)
        {
            m_gameModeManager.StartXR();
            m_character = Instantiate(m_gameModeManager.CharacterPrefab);
        }
        
        foreach (var obj in enableAfterInitGameObjects)
        {
            obj.SetActive(true);
        }
    }
}
