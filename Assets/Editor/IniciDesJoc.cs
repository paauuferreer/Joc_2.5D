using UnityEditor;
using UnityEditor.SceneManagement;

public class IniciDesJoc : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importats, string[] eliminats,
        string[] moguts, string[] rutesAnteriors, bool dominiRecarregat)
    {
        if (!dominiRecarregat)
            return;

        const string ruta = "Assets/Scenes/BotEntrePins.unity";
        SceneAsset escena = AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta);

        if (escena != null)
            EditorSceneManager.playModeStartScene = escena;
    }
}
