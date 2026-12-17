using UnityEditor;
using UnityEngine;

// Startet den Vergleich automatisch: Phase 1 so wie importiert, Phase 2 nach URP-Umstellung der Materialien.
[InitializeOnLoad]
public static class AutoRun
{
    const string Key = "HundTest.Phase";

    static AutoRun()
    {
        EditorApplication.playModeStateChanged -= OnPlayMode;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    public static void Start()
    {
        EditorPrefs.SetInt(Key, 1);
        EditorApplication.delayCall += () => Run("vorher");
    }

    static void Run(string folder)
    {
        HundVergleichBuilder.Build();
        Object.FindFirstObjectByType<VergleichDirector>().captureFolder = folder;
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        EditorApplication.EnterPlaymode();
    }

    static void OnPlayMode(PlayModeStateChange s)
    {
        if (s != PlayModeStateChange.EnteredEditMode) return;
        int phase = EditorPrefs.GetInt(Key, 0);
        if (phase == 1)
        {
            EditorPrefs.SetInt(Key, 2);
            UrpMaterialFix.Fix();
            EditorApplication.delayCall += () => Run("nachher");
        }
        else if (phase == 2)
        {
            EditorPrefs.SetInt(Key, 0);
            Debug.Log("HUNDTEST KOMPLETT");
        }
    }
}
