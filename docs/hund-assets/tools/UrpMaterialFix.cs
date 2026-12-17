using System.Linq;
using UnityEditor;
using UnityEngine;

public static class UrpMaterialFix
{
    // Stellt Built-in-"Standard"-Materialien der Hundepakete auf URP/Lit um.
    [MenuItem("HundTest/Standard-Materialien auf URP umstellen")]
    public static void Fix()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        foreach (var path in AssetDatabase.FindAssets("t:Material", new[] { "Assets/Bublisher", "Assets/ithappy", "Assets/PolyOne" }).Select(AssetDatabase.GUIDToAssetPath))
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null || m.shader.name != "Standard") continue;
            var tex = m.GetTexture("_MainTex");
            var col = m.GetColor("_Color");
            m.shader = lit;
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
            EditorUtility.SetDirty(m);
            Debug.Log("URP-Umstellung: " + path);
        }
        AssetDatabase.SaveAssets();
    }
}
