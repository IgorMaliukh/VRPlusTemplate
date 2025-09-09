using UnityEditor;

[InitializeOnLoad]
public class GameModeMenuItem
{
    private const string MenuName = "VR+/VR Mode";

    private static bool s_enabled;

    static GameModeMenuItem()
    {
        s_enabled = EditorPrefs.GetBool(GameModeManager.UseXRModePrefKey, false);
        EditorApplication.delayCall += () => { PerformAction(s_enabled); };
    }

    [MenuItem(MenuName)]
    private static void ToggleAction()
    {
        PerformAction(!s_enabled);
    }

    private static void PerformAction(bool enabled)
    {
        Menu.SetChecked(MenuName, enabled);
        EditorPrefs.SetBool(GameModeManager.UseXRModePrefKey, enabled);
        s_enabled = enabled;
    }
}