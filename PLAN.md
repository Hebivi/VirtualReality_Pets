# VirtualReality_Pets – Plan

## Ziel
Ein Haustier (zuerst nur **Hund**) in VR/MR, das man ruft, dem man einen Ball wirft und das auf „Sitz“/„Platz“ hört.
Es soll die reale Umgebung respektieren, also nicht durch echte Wände laufen.
Referenz: der Hund aus der Vive-Demo.

## Technik-Entscheidungen (einmal festlegen, dann nicht mehr ändern)
- **Unity-Version:** Unity 6 LTS. Alle drei nutzen **exakt dieselbe Version**, sonst gibt es Merge-Chaos.
- **XR:** Meta XR All-in-One SDK + **MR Utility Kit (MRUK)** für Raumscan und echte Wände/Boden (Quest 3).
- **Sprache:** Meta Voice SDK (Wit.ai).
- **3DGS:** XGrids LCC Unity SDK, läuft vom PC per Link oder Air Link, nicht standalone auf der Quest.
- **Git:** Git LFS für große Dateien (`.ply`, `.lcc`, `.fbx`, `.wav`, Texturen). Splats sind oft mehrere hundert MB.

> Achtung: Ein Gaussian Splat (z. B. der Shiba von SuperSplat) ist **statisch** und lässt sich nicht einfach animieren.
> Für den Hund, der läuft, sitzt und Platz macht, brauchen wir ein **geriggtes 3D-Modell mit Animationen**.
> 3DGS eignet sich eher für die Umgebung oder als Extra.

## Aufgabenverteilung (nach Interaktionen/Verhalten)
| Person | Bereich |
|---|---|
| **A** | Projekt-Setup, Spieler (XR-Rig, Navigation, Ball greifen/werfen), reale Umgebung (MRUK, Wände/Boden, Ballphysik) |
| **B** | Hund: Modell + Animationen, Verhalten als State Machine (Idle → Kommen → Apportieren → Sitz/Platz), NavMesh |
| **C** | Sprache (Name rufen, „Sitz“, „Platz“), 3D-Audio (Bellen etc.), 3DGS-Test mit Link-Streaming |

Arbeitsweise: jede Person auf ihrem eigenen Branch (`feature/...`), Merge über Pull Request in `main`.
Jede Person arbeitet in ihrer **eigenen Test-Szene**, damit nicht alle dieselbe `.unity`-Datei bearbeiten (Szenen lassen sich schlecht mergen).
Treffen an der Uni zum gemeinsamen Testen auf der Brille.

---

## Step 1 – Grundgerüst (diese Woche)

**Person A – Projekt aufsetzen (zuerst, die anderen warten darauf)**
1. Unity-Projekt im Repo-Root anlegen (die `.gitignore` für Unity ist schon da).
2. Meta XR All-in-One SDK installieren, Projekt mit dem *Project Setup Tool* für Quest einrichten.
3. Git LFS einrichten (`git lfs install`, `.gitattributes` für `*.ply *.lcc *.fbx *.wav *.png *.psd`).
4. Unity Editor-Einstellungen: *Asset Serialization = Force Text*, *Version Control = Visible Meta Files*.
5. Ordnerstruktur anlegen: `Assets/_Project/{Scenes,Scripts,Prefabs,Models,Audio}` und je eine Test-Szene pro Person.
6. Mini-Testszene: Boden, XR-Rig, ein greifbarer Würfel. Auf der Quest testen und dann pushen.

**Person B – Hund finden (parallel)**
1. Ein Hunde-Modell mit Rig und Animationen suchen (Asset Store, Sketchfab, Mixamo-kompatibel).
   Mindestens nötig: idle, walk/run, sit, lie down; nice-to-have: bark, pick-up.
   ✅ Erledigt: 3 kostenlose Pakete verglichen, Entscheidung **3D Stylized Animated Dogs Kit** → [docs/hund-assets/VERGLEICH.md](docs/hund-assets/VERGLEICH.md)
2. Nach dem Setup von A: Hund in die eigene Test-Szene, Animator mit den Zuständen anlegen.

**Person C – Sprache & Streaming testen (parallel)**
1. Wit.ai-Account/App anlegen, Intents definieren: `call_pet`, `sit`, `lie_down`.
2. Air Link/Link mit der Quest am PC einrichten und testen, ob es flüssig läuft.
3. Nach dem Setup von A: Voice SDK ins Projekt und testen, ob „Sitz“ im Log erkannt wird.

**Fertig, wenn:** Alle drei haben das Projekt geklont, es öffnet sich ohne Fehler, und die Testszene läuft auf der Quest.

---

## Spätere Steps (grob)
2. **Kernfunktionen einzeln:** Ball werfen (A), Hund läuft per NavMesh zu einem Punkt (B), Sprachbefehl löst eine Aktion aus (C).
3. **Zusammenführen:** Rufen → Hund kommt; Ball werfen → Hund apportiert; Sitz/Platz → Animation.
4. **Reale Umgebung:** Raumscan (MRUK) → NavMesh auf dem echten Boden, Ball prallt an echten Wänden ab.
   Fallback Quest 2: fester virtueller Raum in Größe des Spielbereichs.
5. **Polish:** 3D-Sound, weitere Tiere (Katze + Wollknäuel), 3DGS-Umgebung/Shiba als Extra.
6. **Abgabe:** Demo-Video und Doku.
