# Hund-Assets: Vergleich der kostenlosen Pakete

**Person B (Hund)** · Saharr · Stand 17.12.2026

Ziel: einen kostenlosen, gut aussehenden Hund finden, der möglichst viele unserer Interaktionen schon als Animation mitbringt
(rufen → kommen, Ball holen, „Sitz“, „Platz“, bellen).

## Vorgehen

1. Kostenlose Hunde-Assets recherchiert (Unity Asset Store, itch.io, Sketchfab, Fab) und nach Lizenz, Animationen,
   Render-Pipeline und Polygonzahl vorsortiert.
2. Die drei vielversprechendsten **kostenlosen Unity-Asset-Store-Pakete** in ein leeres Test-Projekt (Unity 6.6) importiert.
3. Mit einem kleinen Editor-Skript ([`tools/DogInventory.cs`](tools/DogInventory.cs)) alle Modelle und Animations-Clips
   automatisch aufgelistet und von jedem Hund ein Vorschaubild pro Animation gerendert (Bilder unten).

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
| Render-Pipeline | Built-in, URP, HDRP | Built-in, URP, HDRP (Umrechnungs-Pakete dabei) | **nur URP** (im Built-in-Test pink) |
| Lizenz | Standard Unity Asset Store EULA | Standard Unity Asset Store EULA | Standard Unity Asset Store EULA |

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

**Animals FREE – Hund** (Grundpose, Idle, Run, Walk – in der Standbild-Vorschau unterscheiden sich die Posen kaum)

![Animals FREE Hund](bilder/animalsfree_hund.png)

**Cartoon Pack – Hund** (Grundpose, Idle, Run – pink, weil das Material nur mit URP funktioniert)

![Cartoon Hund](bilder/cartoonpack_hund.png)

## Offene Punkte / nächste Schritte

- [ ] Dogs Kit in unserem Projekt (Unity 6000.0.85f2, URP) testen: Materialien auf URP umstellen, auf der Quest prüfen.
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
