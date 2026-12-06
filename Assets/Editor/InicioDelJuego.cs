using UnityEditor;
using UnityEditor.SceneManagement;

public class InicioDelJuego : AssetPostprocessor
{
    private static void OnPostprocessAllAssets(string[] importados, string[] eliminados,
        string[] movidos, string[] rutasAnteriores, bool dominioRecargado)
    {
        if (!dominioRecargado)
            return;

        const string ruta = "Assets/Scenes/SaltoEntrePinos.unity";
        SceneAsset escena = AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta);

        if (escena != null)
            EditorSceneManager.playModeStartScene = escena;
    }
}
