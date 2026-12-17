using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Lists every animated model and clip in the project and renders contact sheets.
// Run: Unity -batchmode -projectPath ... -executeMethod DogInventory.Run -quit
public static class DogInventory
{
    const int Cell = 320;
    const int Cols = 4;

    public static void Run()
    {
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Inventory"));
        Directory.CreateDirectory(outDir);
        var report = new StringBuilder();

        // All prefabs (they carry the textured materials) that contain a skinned mesh.
        var models = AssetDatabase.FindAssets("t:Prefab")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.StartsWith("Assets/"))
            .ToList();

        // All clips, grouped by the folder of the package they came from.
        var clips = AssetDatabase.FindAssets("t:AnimationClip")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__"))
                .Select(c => (path: p, clip: c)))
            .ToList();

        report.AppendLine("# Clips");
        foreach (var (path, clip) in clips)
            report.AppendLine($"{path} :: {clip.name} | {clip.length:0.00}s | loop={clip.isLooping} | legacy={clip.legacy}");

        report.AppendLine();
        report.AppendLine("# Models");
        int sheet = 0;
        foreach (var modelPath in models)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (prefab == null || prefab.GetComponentInChildren<SkinnedMeshRenderer>(true) == null) continue;

            string pkgRoot = string.Join("/", modelPath.Split('/').Take(3));
            string baseName = Path.GetFileNameWithoutExtension(modelPath);
            var pkgClips = clips.Where(c => c.path.StartsWith(pkgRoot)).Select(c => c.clip).Distinct().ToList();
            // Kits that prefix clips with the model name: keep only this model's own clips.
            var own = pkgClips.Where(c => c.name.StartsWith(baseName + "_"))
                .GroupBy(c => c.name).Select(g => g.First()).OrderBy(c => c.name).ToList();
            if (own.Count > 0) pkgClips = own;
            // Cartoon pack: keep the clips whose name mentions the model's animal.
            else if (baseName.Contains("Dog")) pkgClips = pkgClips.Where(c => c.name.Contains("Dog")).ToList();
            else if (baseName.Contains("Cat")) pkgClips = pkgClips.Where(c => c.name.Contains("Cat")).ToList();
            int tris = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .Where(r => r.sharedMesh != null).Sum(r => r.sharedMesh.triangles.Length / 3);
            report.AppendLine($"{modelPath} | tris={tris} | clips tried={pkgClips.Count}");

            var names = new List<string>();
            var tex = RenderSheet(prefab, pkgClips, names);
            string file = Path.Combine(outDir, $"sheet_{sheet:00}_{Path.GetFileNameWithoutExtension(modelPath)}.png");
            File.WriteAllBytes(file, tex.EncodeToPNG());
            report.AppendLine($"  sheet: {Path.GetFileName(file)}  order: {string.Join(", ", names)}");
            Object.DestroyImmediate(tex);
            sheet++;
        }

        File.WriteAllText(Path.Combine(outDir, "inventory.txt"), report.ToString());
        Debug.Log("DogInventory done: " + outDir);
    }

    static Texture2D RenderSheet(GameObject prefab, List<AnimationClip> clips, List<string> names)
    {
        var entries = new List<AnimationClip> { null }; // first cell = bind pose
        entries.AddRange(clips);
        int rows = Mathf.CeilToInt(entries.Count / (float)Cols);
        var sheet = new Texture2D(Cols * Cell, rows * Cell, TextureFormat.RGB24, false);
        var fill = Enumerable.Repeat(new Color32(40, 40, 46, 255), sheet.width * sheet.height).ToArray();
        sheet.SetPixels32(fill);

        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.position = Vector3.zero;
        go.transform.rotation = Quaternion.identity;
        var anim = go.GetComponentInChildren<Animator>();

        var lightGo = new GameObject("L");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGo.transform.rotation = Quaternion.Euler(45, -30, 0);
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.6f);

        var camGo = new GameObject("C");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.16f, 0.16f, 0.18f);
        var rt = new RenderTexture(Cell, Cell, 24);
        cam.targetTexture = rt;
        var read = new Texture2D(Cell, Cell, TextureFormat.RGB24, false);

        for (int i = 0; i < entries.Count; i++)
        {
            var clip = entries[i];
            names.Add(clip ? clip.name : "(pose)");
            if (clip && anim && anim.avatar)
            {
                // Evaluate through the Animator so both generic and humanoid clips pose correctly.
                anim.enabled = true;
                var graph = PlayableGraph.Create("inv");
                var output = AnimationPlayableOutput.Create(graph, "o", anim);
                var cp = AnimationClipPlayable.Create(graph, clip);
                output.SetSourcePlayable(cp);
                cp.SetTime(clip.length * 0.5f);
                graph.Evaluate();
                graph.Destroy();
            }
            else if (clip) clip.SampleAnimation(go, clip.length * 0.5f);

            var b = Bounds(go);
            float size = b.extents.magnitude;
            cam.fieldOfView = 30f;
            cam.transform.position = b.center + new Vector3(1f, 0.4f, 0.7f).normalized * size * 4.2f;
            cam.transform.LookAt(b.center);
            cam.Render();
            RenderTexture.active = rt;
            read.ReadPixels(new Rect(0, 0, Cell, Cell), 0, 0);
            read.Apply();
            RenderTexture.active = null;

            int cx = (i % Cols) * Cell, cy = (rows - 1 - i / Cols) * Cell;
            sheet.SetPixels(cx, cy, Cell, Cell, read.GetPixels());
        }
        sheet.Apply();

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(lightGo);
        Object.DestroyImmediate(camGo);
        rt.Release();
        Object.DestroyImmediate(read);
        return sheet;
    }

    static Bounds Bounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}
