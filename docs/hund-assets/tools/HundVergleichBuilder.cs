using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class HundVergleichBuilder
{
    const string ScenePath = "Assets/_HundTest/HundVergleich.unity";

    [MenuItem("HundTest/Vergleichsszene bauen")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var report = new StringBuilder();

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Boden";
        floor.transform.localScale = new Vector3(2f, 1f, 1f);

        var cam = Camera.main;
        cam.transform.position = new Vector3(0f, 1.0f, -5.2f);
        cam.transform.LookAt(new Vector3(0f, 0.45f, 0f));
        cam.fieldOfView = 35f;

        var director = new GameObject("VergleichDirector").AddComponent<VergleichDirector>();

        var entries = new (string label, string prefab, string fallbackController, float yaw)[]
        {
            ("Dogs Kit – Schäferhund", "Assets/Bublisher/3D Stylized Animated Dogs Kit/Prefabs/germanshepherd.prefab", null, 130f),
            ("Dogs Kit – Corgi", "Assets/Bublisher/3D Stylized Animated Dogs Kit/Prefabs/corgi.prefab", null, 130f),
            ("Animals FREE – Dog_001", "Assets/ithappy/Animals_FREE/Prefabs/Dog_001.prefab", "Assets/ithappy/Animals_FREE/Animations/Animation_Controllers/Dog.controller", 130f),
            ("Cartoon Pack – Dog", "Assets/PolyOne/Cartoon Dog, Cat/Prefab/SM_CartoonAnimal_Dog.prefab", "Assets/PolyOne/Cartoon Dog, Cat/Animation/Dog/Controller_CartoonAnimal_Dog.controller", 310f),
        };

        float x = -2.4f;
        foreach (var e in entries)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(e.prefab);
            if (prefab == null) { report.AppendLine("FEHLT: " + e.prefab); x += 1.6f; continue; }
            // In einen Eltern-Slot packen: manche Clips (Cartoon Pack) animieren die eigene Wurzel-Transform.
            var go = new GameObject("Slot " + e.label);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, go.transform);
            go.transform.position = new Vector3(x, 0f, 0f);
            go.transform.rotation = Quaternion.Euler(0f, e.yaw, 0f);

            // Auf gleiche Höhe (0,6 m) bringen, Originalgröße notieren.
            var b = Bounds(go);
            float h = b.size.y;
            float s = h > 0.001f ? 0.6f / h : 1f;
            go.transform.localScale *= s;
            b = Bounds(go);
            go.transform.position += new Vector3(x - b.center.x, -b.min.y, -b.center.z);
            // Eigene Steuer-Skripte der Pakete aus (ithappy liest alte Input-API -> Fehler mit Input System)
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
            {
                report.AppendLine($"{e.label}: Skript {mb.GetType().FullName} deaktiviert");
                mb.enabled = false;
            }

            var anim = go.GetComponentInChildren<Animator>();
            if (anim == null) anim = inst.AddComponent<Animator>();
            if (anim.runtimeAnimatorController == null && e.fallbackController != null)
                anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(e.fallbackController);
            anim.applyRootMotion = false;

            var rac = anim.runtimeAnimatorController;
            AnimatorOverrideController ovr = rac as AnimatorOverrideController;
            var ctrl = (ovr != null ? ovr.runtimeAnimatorController : rac) as AnimatorController;
            var states = new List<string>();
            if (ctrl != null && ctrl.parameters.Any(p => p.name == "AnimationID"))
            {
                // Dogs Kit wird über den Int-Parameter AnimationID gesteuert (Start/Cycle/End laufen automatisch)
                string[] n = { "Breathing", "WigglingTail", "Walking01", "Walking02", "Running", "Eating (Start>Cycle)", "Angry (Start>Cycle)", "Sitting (Start>Cycle)" };
                for (int i = 0; i < n.Length; i++) states.Add($"@{n[i]} [ID {i}];#AnimationID={i}");
            }
            else if (ctrl != null)
            {
                foreach (var cs in ctrl.layers[0].stateMachine.states)
                {
                    var clip = cs.state.motion as AnimationClip;
                    if (ovr != null && clip != null) clip = ovr[clip];
                    string name = cs.state.name;
                    if (cs.state.motion is BlendTree)
                    {
                        // ithappy steuert per Parametern: Vert=0 Stehen, Vert=1 + State=0 Gehen, State=1 Rennen
                        states.Add("@idle (Vert=0);Vert=0;State=0");
                        states.Add("@walk (Vert=1, State=0);Vert=1;State=0");
                        states.Add("@run (Vert=1, State=1);Vert=1;State=1");
                        continue;
                    }
                    if (clip == null) { report.AppendLine($"{e.label}: Zustand {name} hat KEINEN Clip"); continue; }
                    states.Add(name);
                }
            }

            var label = new GameObject("Label");
            label.transform.position = new Vector3(x, 0.72f, 0f);
            label.transform.rotation = Quaternion.LookRotation(label.transform.position - cam.transform.position);
            var tm = label.AddComponent<TextMesh>();
            tm.anchor = TextAnchor.LowerCenter;
            tm.alignment = TextAlignment.Center;
            tm.characterSize = 0.022f;
            tm.fontSize = 48;
            tm.color = Color.black;
            tm.text = e.label;

            int tris = go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Sum(r => r.sharedMesh ? r.sharedMesh.triangles.Length / 3 : 0);
            var shaders = go.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.shader.name).Distinct();
            report.AppendLine($"{e.label}: Originalhöhe {h:0.00} m, Skalierung x{s:0.00}, {tris} Dreiecke, Shader [{string.Join(", ", shaders)}], Controller {(rac ? rac.name : "keiner")}, Zustände [{string.Join(", ", states)}]");

            director.dogs.Add(new VergleichDirector.Dog { label = e.label, animator = anim, text = tm, states = states, slotX = x });
            x += 1.6f;
        }

        Directory.CreateDirectory("Assets/_HundTest");
        EditorSceneManager.SaveScene(scene, ScenePath);
        File.WriteAllText(Path.GetFullPath("Captures_aufbau.txt"), report.ToString());
        Debug.Log("AUFBAU\n" + report);
    }

    // Echte Ausdehnung aus der gebackenen Pose (Renderer-Bounds von Skinned Meshes sind oft daneben).
    static Bounds Bounds(GameObject go)
    {
        bool first = true;
        var b = new Bounds();
        var tmp = new Mesh();
        foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            r.BakeMesh(tmp, false);
            foreach (var v in tmp.vertices)
            {
                var w = r.transform.TransformPoint(v);
                if (first) { b = new Bounds(w, Vector3.zero); first = false; } else b.Encapsulate(w);
            }
        }
        Object.DestroyImmediate(tmp);
        return b;
    }
}
