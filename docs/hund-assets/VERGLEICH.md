# Hund-Assets: Vergleich der kostenlosen Pakete

**Person B (Hund)** · Saharr · Stand 17.12.2026 (inkl. Play-Mode-Test im Teamprojekt)

Ziel: einen kostenlosen, gut aussehenden Hund finden, der möglichst viele unserer Interaktionen schon als Animation mitbringt
(rufen → kommen, Ball holen, „Sitz“, „Platz“, bellen).

## Vorgehen

1. Kostenlose Hunde-Assets recherchiert (Unity Asset Store, itch.io, Sketchfab, Fab) und nach Lizenz, Animationen,
   Render-Pipeline und Polygonzahl vorsortiert.
2. Die drei vielversprechendsten **kostenlosen Unity-Asset-Store-Pakete** in ein leeres Test-Projekt (Unity 6.6) importiert.
3. Mit einem kleinen Editor-Skript ([`tools/DogInventory.cs`](tools/DogInventory.cs)) alle Modelle und Animations-Clips
   automatisch aufgelistet und von jedem Hund ein Vorschaubild pro Animation gerendert (Bilder unten).
4. **Praxistest in einer Kopie unseres Teamprojekts** (Unity 6000.0.85f2, URP, Meta XR): alle Hunde nebeneinander in eine
   Testszene gestellt, im **Play-Mode** jede Animation über den echten Animator-Parameter abgespielt, gemessen, ob sich das
   Skelett bewegt, und pro Animation einen Screenshot gemacht. Siehe [Test im Teamprojekt](#test-im-teamprojekt-urp-play-mode).

## Ergebnis auf einen Blick

| | **3D Stylized Animated Dogs Kit** | **Animals FREE** (ithappy) | **Free Pack – Cartoon Dog, Cat** |
|---|---|---|---|
| Link | [Asset Store](https://assetstore.unity.com/packages/3d/characters/animals/mammals/3d-stylized-animated-dogs-kit-284699) | [Asset Store](https://assetstore.unity.com/packages/3d/characters/animals/animals-free-260727) | [Asset Store](https://assetstore.unity.com/packages/3d/characters/animals/free-pack-cartoon-dog-cat-379484) |
| Hunde | **5** (Chihuahua, Corgi, Mischling, Schäferhund, Mops) | 1 (+ Katze, Pferd, Tiger, Reh, Pinguin, Huhn) | 1 (+ Katze) |
| Stil | Stylized, handgemalte Texturen | Low Poly, einfarbige Palette | Cartoon, sehr rund |
| Dreiecke pro Hund | ~5.700–7.200 | ~1.000 | ~2.500 |
| Stehen / Idle | ✅ Breathing, WigglingTail | ✅ | ✅ |
| Gehen | ✅ 2 Varianten | ✅ | ❌ |
| Rennen | ✅ | ✅ | ✅ |
| Sitz | ✅ Start + Loop | ❌ | ❌ |
| Platz (hinlegen) | ❌ | ❌ | ❌ |
| Ball aufheben | ✅ über „Eating“ (Kopf runter) | ❌ | ❌ |
| Bellen | ✅ über „Angry“ (+ Sound) | ❌ | ❌ |
| Fertiger Animator | ✅ ein Controller, Steuerung über `AnimationID` (int) | ✅ pro Tier, nur Idle/Walk/Run | ✅ nur Idle/Run |
| Render-Pipeline | Built-in, URP, HDRP – **in unserem URP-Projekt aber erst pink**, Materialien müssen umgestellt werden (1 Klick) | URP-Umrechnungspaket liegt bei, funktioniert damit sofort | **nur URP**, Unlit-Shader (flach, ohne Licht/Schatten auf dem Fell) |
| Originalgröße (Höhe inkl. Ohren) | Schäferhund 0,80 m, Corgi 0,52 m | 0,70 m | 1,01 m (viel zu groß für einen Welpen) |
| Probleme im Teamprojekt | keine nach Material-Umstellung | Mitgeliefertes Steuer-Skript nutzt alte Input-API → **Dauer-Fehler** mit unserem Input System, muss deaktiviert werden | Clips bewegen die Wurzel des Modells → Hund muss in ein Eltern-Objekt, sonst lässt er sich nicht platzieren/drehen |
| Lizenz | Standard Unity Asset Store EULA | Standard Unity Asset Store EULA | Standard Unity Asset Store EULA |

## Test im Teamprojekt (URP, Play-Mode)

Testszene: alle vier Hunde nebeneinander, auf gleiche Höhe skaliert. Ein Test-Skript
([`tools/VergleichDirector.cs`](tools/VergleichDirector.cs)) schaltet alle 4 Sekunden die nächste Animation durch –
genau so, wie wir die Hunde später auch steuern würden (Dogs Kit über `AnimationID`, Animals FREE über `Vert`/`State`).

**So kommt das Dogs Kit an – pink.** Die Materialien nutzen den Built-in-Shader „Standard“, den URP nicht kennt:

![Vorher: pink in URP](bilder/urp_vorher_pink.png)

**Nach der Material-Umstellung auf URP/Lit – alle 8 Animationen im Play-Mode** (Reihenfolge zeilenweise:
Breathing, WigglingTail, Walking01, Walking02, Running, Eating, Angry, Sitting):

![Play-Mode, alle Animationen](bilder/urp_playmode_alle_animationen.png)

Was der Test gezeigt hat:

- **Dogs Kit:** Alle Animationen laufen. Sitzen, Fressen/Aufheben (Kopf zum Boden) und Angry sehen deutlich unterschiedlich aus –
  genau das, was wir für „Sitz“, „Ball holen“ und „Bellen“ brauchen. Wichtig: Die Animationen werden **nur über den Parameter
  `AnimationID`** gesteuert (0 Breathing, 1 WigglingTail, 2 Walking01, 3 Walking02, 4 Running, 5 Eating, 6 Angry, 7 Sitting).
  Start → Loop → Ende laufen dabei automatisch. `Animator.Play("…")` direkt aufrufen funktioniert **nicht**, der Hund springt sofort zurück.
- **Animals FREE:** Die Animationen **funktionieren doch** (im ersten Test mit Standbildern sah es so aus, als ob nicht).
  Gesteuert wird über `Vert` (0 = stehen, 1 = laufen) und `State` (0 = gehen, 1 = rennen). Das mitgelieferte Skript
  `MovePlayerInput` wirft in unserem Projekt aber bei jedem Frame Fehler, weil wir das neue Input System benutzen.
- **Cartoon Pack:** Sieht in URP richtig aus (nicht mehr pink), wirkt durch den Unlit-Shader aber flach. Hat nur Idle und Run.
- Gemessene Skelett-Bewegung pro Animation (zeigt, dass wirklich animiert wird): [`tools/playmode_bewegung.txt`](tools/playmode_bewegung.txt).

**Fazit des Praxistests:** Die Entscheidung für das Dogs Kit bleibt. Einzige Arbeit vorab: Materialien auf URP umstellen
(*Window → Rendering → Render Pipeline Converter → Material Upgrade* oder unser Skript [`tools/UrpMaterialFix.cs`](tools/UrpMaterialFix.cs)).

## Entscheidung

**3D Stylized Animated Dogs Kit** – es ist das einzige kostenlose Paket mit Sitzen, Bellen und einer Aufheben-Bewegung,
sieht am besten aus und ist mit ~6.500 Dreiecken pro Hund trotzdem leicht genug für die Quest.
Vorschlag: **Schäferhund** oder **Corgi** als Haupt-Hund.

Die anderen beiden fallen raus: Sie haben nur Stehen/Gehen/Rennen. Animals FREE ist trotzdem interessant,
falls wir später eine **Katze** brauchen (gleicher Stil, gleiche Steuerung).

### Was noch fehlt und wie wir es lösen

| Fehlt | Lösung |
|---|---|
| **Platz (hinlegen)** | Kurzfristig: „Platz“ = Sitz-Animation + eigener Sound. Später: eigene Hinlege-Pose in Blender auf dem vorhandenen Skelett (~½ Tag). |
| **Bellen-Sound** | Freien Bell-Sound (z. B. freesound.org, CC0) als 3D-Audio am Hundekopf abspielen, zusammen mit `AngryStart`. |
| **Apportieren** | Keine Animation nötig, das ist Logik: NavMesh zum Ball → `EatingStart` → Ball am Kopf-Knochen festmachen → zurücklaufen. |
| Einzelne Clips fehlen je Hund | Schäferhund ohne `EatingEnd`, Corgi/Mischling ohne `AngryEnd` – Übergang einfach direkt zurück zu `Breathing`. |

## Animationen im Dogs Kit (Animator-States)

`Breathing` · `WigglingTail` · `Walking01` · `Walking02` · `Running` · `SittingStart` · `SittingCycle` · `SittingEnd` ·
`EatingStart` · `EatingCycle` · `EatingEnd` · `AngryStart` · `AngryCycle` · `AngryEnd`

Zuordnung zu unseren Interaktionen:

| Interaktion | States |
|---|---|
| Warten | `Breathing`, zwischendurch `WigglingTail` |
| Name rufen → kommt | `Running` (weit weg) / `Walking01` (nah) |
| „Sitz“ | `SittingStart` → `SittingCycle` |
| Ball holen | `Running` → `EatingStart` (aufheben) → `Running` zurück |
| Bellen | `AngryStart` → `AngryCycle` + Sound |
| Freuen | `WigglingTail` |

## Vorschaubilder

Je ein Bild pro Animation (Pose in der Mitte des Clips).

**Dogs Kit – Schäferhund**  
Reihenfolge: Grundpose, AngryCycle, AngryEnd, AngryStart, Breathing, EatingCycle, EatingStart, Running, SittingCycle, SittingStart, Walking01, Walking02, WigglingTail

![Schäferhund](bilder/dogskit_schaeferhund.png)

**Dogs Kit – Corgi**  
Reihenfolge: Grundpose, AngryCycle, AngryStart, Breathing, EatingCycle, EatingEnd, EatingStart, Running, SittingCycle, SittingStart, Walking01, Walking02, WigglingTail

![Corgi](bilder/dogskit_corgi.png)

**Animals FREE – Hund** (Grundpose, Idle, Run, Walk – im Standbild kaum Unterschied; im Play-Mode-Test bewegt er sich aber richtig, siehe oben)

![Animals FREE Hund](bilder/animalsfree_hund.png)

**Cartoon Pack – Hund** (Grundpose, Idle, Run – hier pink, weil der erste Test in Built-in lief; in URP korrekt, siehe oben)

![Cartoon Hund](bilder/cartoonpack_hund.png)

## Offene Punkte / nächste Schritte

- [x] Dogs Kit in unserem Projekt (Unity 6000.0.85f2, URP) getestet: läuft nach Material-Umstellung, alle Animationen ok.
- [ ] Auf der Quest prüfen (Performance, Größe im Raum – Original-Schäferhund ist 0,80 m hoch).
- [ ] Hund in `Test_Saharr.unity` einbauen, Animator an eigenes Verhalten-Skript anbinden (State Machine: Warten → Kommen → Apportieren → Sitz).
- [ ] Klären, wie wir Asset-Store-Pakete teilen: Unser Repo ist **öffentlich**, die Asset-Store-Lizenz erlaubt keine Weitergabe der Original-Dateien.
      Vorschlag: Jede:r fügt das (kostenlose) Paket selbst über „Add to My Assets“ hinzu und importiert es lokal; der Ordner wird per `.gitignore` ausgeschlossen.
- [ ] Freien Bell-Sound aussuchen.

## So kann man den Test wiederholen

1. Pakete im Asset Store zu „My Assets“ hinzufügen, in Unity über *Window → Package Management → My Assets* herunterladen und importieren.
2. [`tools/DogInventory.cs`](tools/DogInventory.cs) in einen `Editor`-Ordner legen.
3. Unity im Batchmode starten:
   `Unity.exe -batchmode -quit -projectPath <Projekt> -executeMethod DogInventory.Run`
4. Ergebnis liegt in `<Projekt>/Inventory/` (`inventory.txt` + ein PNG pro Modell).

Play-Mode-Test im Teamprojekt:

1. Pakete importieren (bei Animals FREE zusätzlich `Render_Pipeline_Convert/Unity_6_URP_source.unitypackage`).
2. `VergleichDirector.cs` in einen Ordner unter `Assets/`, `HundVergleichBuilder.cs`, `UrpMaterialFix.cs` und `AutoRun.cs` in einen `Editor`-Ordner legen.
3. Unity starten mit `-executeMethod AutoRun.Start`: baut die Szene, spielt alles einmal so wie importiert und einmal nach der
   URP-Umstellung ab. Screenshots + Messwerte landen in `<Projekt>/Captures/vorher` und `.../nachher`.
