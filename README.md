# VOID 👁️ Crimson Eye

**You move the mouse. It makes eye contact.**

![A glowing red eye drawn entirely from tiny ASCII characters](preview.png)

Move your cursor in a slow circle. Stop for three seconds and the eye starts looking around on its own. Click to make it blink.

Yes, that counts as winning the staring contest.

## Give it a screen

[Download the ZIP](https://github.com/iced27/ASCII/archive/refs/heads/main.zip), unzip it, then open **Crimson Eye → Crimson Eye.html** in your browser. It runs offline. No install, no webcam, just a suspicious amount of punctuation.

**Try this first** — press **F** for fullscreen, **H** to hide the controls, then **G** to cycle through all five eyes. Each gets 14 seconds to judge your desktop.

## Pick your staring opponent

| Key | Eye | Personality |
| --- | --- | --- |
| 1 | 🔴 Crimson Eye | Knows exactly which tab is playing audio. |
| 2 | 🔵 Blue Tide | The one you meet first. Calm until you move. |
| 3 | 🟢 Basilisk | Best approached through a mirror. |
| 4 | 🟣 Starfall | Has been looking at the same star since 1998. |
| 5 | 🟠 Clockwork | Blinks on company time. |

Use **←** and **→** to switch eyes. **Click** or press **B** to blink, **Space** to freeze the moment, and **F1** for help.

## Prefer Windows Terminal?

Open PowerShell in the `Crimson Eye` folder. With the .NET Framework 4.x compiler installed, run

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo Crimson.cs
.\Crimson.exe
```

Press **Q** to escape the staring contest. Fullscreen with **F** is browser-only.

## Zoom in

The bright spots are little clusters of letters and symbols. The [browser version](Crimson%20Eye/Crimson%20Eye.html) draws a sheet of colored characters once, then picks from it every frame to build the iris, lashes, and reflections. The [terminal version](Crimson%20Eye/Crimson.cs) paints the same idea one console cell at a time.

Somewhere in that eye, a single `@` is doing its best.
