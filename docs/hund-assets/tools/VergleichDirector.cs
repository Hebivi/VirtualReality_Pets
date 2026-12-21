using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Spielt bei allen Hunden gleichzeitig die Animationen nacheinander ab,
// misst ob sich die Knochen bewegen und macht pro Schritt einen Screenshot.
public class VergleichDirector : MonoBehaviour
{
    [System.Serializable]
    public class Dog
    {
        public string label;
        public Animator animator;
        public TextMesh text;
        public List<string> states = new List<string>();
        public float slotX;
    }

    public List<Dog> dogs = new List<Dog>();
    public float secondsPerState = 4f;
    public bool capture = true;
    public string captureFolder = "vorher";

    IEnumerator Start()
    {
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Captures", captureFolder));
        Directory.CreateDirectory(dir);
        var log = new StringBuilder();
        int steps = 0;
        foreach (var d in dogs) steps = Mathf.Max(steps, d.states.Count);

        bool placed = false;
        for (int k = 0; k < steps; k++)
        {
            foreach (var d in dogs)
            {
                if (d.states.Count == 0) continue;
                string s = d.states[k % d.states.Count];
                if (s.StartsWith("@"))
                {
                    // Blend-Tree-Steuerung: "@Anzeige;Param=Wert;Param=Wert"
                    var parts = s.Substring(1).Split(';');
                    for (int i = 1; i < parts.Length; i++)
                    {
                        var kv = parts[i].Split('=');
                        if (kv[0].StartsWith("#")) { d.animator.SetInteger(kv[0].Substring(1), int.Parse(kv[1])); continue; }
                        d.animator.SetFloat(kv[0], float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture));
                    }
                    s = parts[0];
                }
                else d.animator.Play(s, 0, 0f);
                d.text.text = d.label + "\n" + s;
            }

            if (!placed)
            {
                // Nach dem ersten Frame jeden Hund anhand seiner sichtbaren Ausdehnung auf seinen Platz schieben
                yield return null;
                foreach (var d in dogs)
                {
                    var r = d.animator.GetComponentInChildren<SkinnedMeshRenderer>();
                    var c = r.bounds.center;
                    var root = d.animator.transform.parent != null ? d.animator.transform.parent : d.animator.transform;
                    root.position += new Vector3(d.slotX - c.x, 0f, -c.z);
                }
                placed = true;
            }
            // Knochenbewegung über die Dauer des Zustands messen.
            var before = new List<Vector3[]>();
            foreach (var d in dogs) before.Add(Snapshot(d.animator));
            var maxDelta = new float[dogs.Count];
            float t = 0f;
            bool shot = false;
            while (t < secondsPerState)
            {
                yield return null;
                t += Time.deltaTime;
                for (int i = 0; i < dogs.Count; i++)
                {
                    var now = Snapshot(dogs[i].animator);
                    for (int b = 0; b < now.Length && b < before[i].Length; b++)
                        maxDelta[i] = Mathf.Max(maxDelta[i], (now[b] - before[i][b]).magnitude);
                }
                if (capture && !shot && t > secondsPerState * 0.75f)
                {
                    Shot(Path.Combine(dir, $"schritt_{k:00}.png"));
                    shot = true;
                }
            }
            for (int i = 0; i < dogs.Count; i++)
            {
                var d = dogs[i];
                if (d.states.Count == 0) continue;
                log.AppendLine($"{k:00} | {d.label} | {d.text.text.Split('\n')[1]} | max. Knochenbewegung {maxDelta[i] * 100f:0.0} cm");
            }
        }
        File.WriteAllText(Path.Combine(dir, "bewegung.txt"), log.ToString());
        Debug.Log("VERGLEICH FERTIG\n" + log);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }

    static void Shot(string file)
    {
        var cam = Camera.main;
        var rt = new RenderTexture(1800, 640, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        cam.targetTexture = null;
        RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        Destroy(rt);
        Destroy(tex);
    }

    static Vector3[] Snapshot(Animator a)
    {
        var bones = a.GetComponentsInChildren<Transform>();
        var p = new Vector3[bones.Length];
        for (int i = 0; i < bones.Length; i++) p[i] = a.transform.InverseTransformPoint(bones[i].position);
        return p;
    }
}
