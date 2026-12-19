# Say Again

vatSys plugin that keeps the last few minutes of AFV frequency calls and hotline/coldline coord in memory so you can replay a missed call. Replay keys in vatSys's Keyboard settings, and a Say Again page on the VSCS to browse (the selected aircraft's calls highlighted) and play back. Memory only, never saved, wiped on disconnect.

| Say Again page | Playing | Settings |
| --- | --- | --- |
| ![Say Again page](docs/images/preview-vscs-3-page.png) | ![Playing](docs/images/preview-vscs-4-playing.png) | ![Settings](docs/images/preview-vscs-5-settings.png) |

*Previews are rendered offline, so vatSys's own VSCS buttons (left) can't draw and show a red cross; in vatSys they appear as normal.*

## Details

Keeps the last few minutes of received AFV transmissions, and of hotline/coldline coordination, in memory so a controller can replay a missed call with one key.

- **One clip per transmission, per frequency**, tagged with callsign and frequency. Two stations on different frequencies at once become two clips.
- **Replay key** sits in vatSys's own *Settings → Keyboard* window, under *Quick Text*, as **Replay Last**. It captures exactly like PTT: left click for keyboard/mouse/joystick, right click for keyboard/mouse only, middle click to clear. It works when vatSys isn't focused.
- **Each key plays the most recent call of its kind** (Replay Last: frequency; Replay Coord: line call). Pressing it again while it's playing pauses it, and pressing while paused resumes. After it finishes, pressing again plays that same call from the start; once a newer call comes in, the key plays that one instead. Your own transmissions are skipped. Older calls are on the Say Again page.
- Replay plays through vatSys's AFV output, so you hear it on the same headset and extra outputs at the vatSys volume.
- **Your own voice too**: your frequency transmissions (only real ones: PTT held with AFV connected and a frequency set to Transmit, one clip per press, on that frequency; pressing PTT as an observer records nothing) and your side of open lines (mixed into the line call's clip). Your frequency transmissions get vatSys's AFV mic gain, as AFV applies it. On lines vatSys sends the raw mic, so each side of a line call is brought up to a normal speech level (boost only, at most 8x) before mixing. Your transmissions show as "You" in the list and "YOU" on the VSCS.
- **Coord replay** (hotline/coldline), on its own key, **Replay Coord**, kept for up to **10 minutes**. Each line call becomes one clip with **both sides mixed** as you heard them (the other controller and you), labelled with who the call was with (e.g. `ML-BIK_CTR`). A call lasts from when vatSys opens the line until it closes it (vatSys's own hotline/coldline state; ringing doesn't count), pauses included at their real length (calls over 5 minutes are split). In the list its Freq shows **Hotline** or **Coldline**, and Callsign shows who the line was with, even if they never spoke (not you). A call nobody spoke on is still listed, with "silent" as its length; it has nothing to play, so the keys and ▲/▼ skip it. It plays back through vatSys's coord output at the coord volume. Only lines you had open are recorded, because vatSys mutes the others. Both sides are kept.
- **Frequency and coord kept apart**: a line is an open mic, so when a controller (or you) keys PTT with a line open, the same words arrive on frequency and on the line. vatSys also mixes each controller's frequency audio faintly into their line. Those coord copies are dropped and only the frequency clip is kept. The status line under Settings shows how many coord utterances were heard from others and from you, and how many were dropped as copies.
- **Say Again page on the VSCS**, in the page area where Setup, Coord and Text go:
  - **Getting there:** **Say Again** is a fifth menu button under Group, behaving like Setup, Coord and Text. The plugin raises the VSCS window's minimum height (318 → 386 px) so it always fits, and puts vatSys's original minimum back when it unloads. Clicking a frequency or menu button leaves the page, like any page change.
  - **Buttons:** Settings, ▲ (next), ▶ (play/pause, underlined), ▼ (previous), and AFK under them. Next moves up the list (newer), Previous down it (older), in table order (frequency and coord together, newest first). While the page is open only Say Again (and AFK, while it's on) shows pressed (vatSys sits on its Monitor page underneath). While a call plays, Play becomes a status button (in the VSCS receiving colour, like a frequency button receiving, with who and where, e.g. `QFA123` / `118.500`); click to pause, right click to stop. A call that finishes just stops.
  - **Call-outs:** **Last Tx** (`Callsign - FREQ (X mins ago)`, the most recent frequency call) and **Selected** (`callsign, name` of the pilot selected in vatSys). While a pilot is selected, that aircraft's calls are highlighted in the list (rows tinted with vatSys's Highlighted Text colour; turn it off with **Highlight Selected Pilot** in Settings). Nothing is hidden, and ▲/▼ still step through every call.
  - **List:** Ago (whole minutes), Freq, Callsign, Length, with a **progress bar** under it showing how far into the replay you are.
  - **Settings** (hidden until the Settings button is pressed, fits without scrolling), in three pages: **Replay** (Keep Calls, Keep Coord, Volume, Speed, Stop On New Call, Highlight Selected Pilot), **Media** (Pause Media, Resume Media, Duck Discord, Duck By) and **Alerts** (Handoff Alert, Volume, Repeat). The listening status is shown under all of them.
  - **Pause Media** (off by default): while the radio is busy (receiving, transmitting, or a hotline/coldline open), a Say Again replay playing, or a handoff tone playing, other apps' media is paused through Windows' media controls (Spotify, browser tabs, Media Player and anything else shown in the volume flyout's media panel). It resumes after the radio has been quiet for the **Resume Media** time: 1-5 seconds (2 by default), or **Never**, which leaves it paused for you to resume yourself. Only media that was playing is paused and resumed. Apps that don't use Windows' media controls aren't affected.
  - **Duck Discord** (off by default): at the same times, Discord's volume (Discord, PTB or Canary, in the Windows volume mixer) is lowered by the **Duck By** amount: 10-100% (50% by default; 100% silences it). It comes back after the Resume Media time, or 2 seconds when that is Never, and is put back when vatSys closes.
  - **While a call replays and the page isn't open**, Say Again itself shows who and where in the VSCS receiving colour; right click stops it. Only one replay plays at a time.
- **Replay speed** 1.00x–2.00x (pitch unchanged), set in the Say Again window.
- Replay stops automatically when you key PTT, and (optionally, on by default) when a new call comes in.
- **Tx Hum** (always on): a faint 50 Hz mains hum under your own frequency transmissions, as heard on real Australian ATC frequencies, so pilots and other controllers hear it too. It's the background hum of a real Airservices voice recording: 50 Hz with its harmonics at 100, 150, 250, 450 and 500 Hz (250 Hz and 50 Hz the strongest), in the recorded balance, at -56.4 dBFS in all, roughly 38 dB under normal speech, before AFV's mic gain. It's mixed into vatSys's AFV mic, so it's only sent while PTT is held, never on hotlines/coldlines, and it's in your own replayed transmissions too. If a vatSys update changes vatSys's mic mixer, only the hum switches off.
- **Handoff Alert** (off by default; from Matt's Handoff Alert plugin, now part of Say Again): turn it on with the **Handoff Alert** button on the VSCS Setup page or in Settings → Alerts.
  - A handoff to you plays a rising two-tone, repeated every **Repeat** seconds (3-10, 5 by default, or Off) until you accept, refuse or it's withdrawn.
  - Your handoff accepted: a falling two-tone. Refused: a flat tone (from vatSys's "Handoff refused by ..." message).
  - A plan you were handing off that disappears (pilot disconnected, plan dropped) plays nothing.
  - Tones play through vatSys's alert output at vatSys's alert volume. If all configured speaker outputs are unavailable, they use vatSys's primary output device and VSCS tone volume. Windows' default output is used only if vatSys audio is unavailable. They're generated in memory.
  - If the separate Handoff Alert plugin is still installed, Say Again says so once: remove `HandoffAlertPlugin.dll`, or you'll hear every tone twice.
- **AFK** (Say Again page, under ▼; pressed while on): calls and coord made while it's on are kept until the usual keep time after you turn it off (older calls expire as normal; the 200-call cap and disconnect wipe still apply). It also turns on vatSys's Tools → Request Break (once you're connected as ATC) and turns it off with AFK; turning Request Break off yourself ends AFK. Always off when vatSys starts. The Say Again list marks the time away with thin lines, **Away from Keyboard 0402Z** and **Back at Keyboard 0431Z** (UTC); markers for the latest AFK period appear immediately, while older markers show only while calls remain on both sides.

## Privacy

- Audio is held **only in memory**, recorded at 8 kHz (radio bandwidth) and compressed with Opus (about 1 KB/s). It is never written to disk, logged, exported or copied anywhere.
- Calls are wiped (overwritten with zeros) after the retention time (frequency 1–5 min, coord 1–10 min; both are hard limits), on AFV/VATSIM disconnect, and when vatSys closes.
- The settings file (`%LOCALAPPDATA%\AFVReplay\settings.xml`) holds only preferences: the two key bindings, retention times, volume, speed, and the on/off options and times (Stop On New, Highlight, Pause Media, Resume Media, Duck Discord, Duck By, Handoff Alert, Handoff Volume, Repeat).
- Limitation: anything in a process's memory can be read by someone with a memory dump of their own PC. This design makes the data short-lived and unavailable through any normal means, which is as far as a plugin can go.

## How it works

vatSys runs the AFV client in-process. Each frequency's receiver feeds a mixer before the headset. The plugin swaps each receiver in that mixer for a pass-through *tap* that copies the audio and listens to AFV's own "who is transmitting" events to cut clips. A replay player is added to the same mixer. It re-checks twice a second because AFV adds and removes receivers as frequencies change, and rebuilds everything on reconnect.

Coord audio comes from vatSys's own Mumble client, not AFV. An open line streams continuously (vatSys has no push-to-talk or gate on lines), so utterances are found by level against each controller's own noise floor: a 30 ms onset, 300 ms pre-roll and 1.2 s hangover. The plugin listens on the client's "audio received" event and adds its coord player to the client's output mixer. If a vatSys update changes any of that, only coord replay switches off.

The Tx Hum is a generated source added to vatSys's AFV mic mixer (the same mixer that combines your main and extra input devices before AFV's mic gain and PTT gating), and moved across when vatSys restarts its audio.

All use of vatSys/AFV internals is in [VatSysBridge.cs](src/AFVReplay/VatSys/VatSysBridge.cs). At startup the plugin checks every internal it needs. If a vatSys update has changed any of them, it disables itself and reports this in the vatSys error window instead of misbehaving.

Built and tested against **vatSys 0.4.9305.35667**.

## Install

**vatSys Launcher:** install **Say-Again** from the launcher's plugin list (once listed). It goes into `Plugins\Say-Again` and the launcher keeps it up to date.

**Manually:** download `Say-Again-v<version>.zip` from the [latest release](https://github.com/Verbjimtim/Say-Again/releases/latest) and unzip it into `Documents\vatSys Files\Profiles\<profile>\Plugins\Say-Again` (one profile) or `vatSys\bin\Plugins\Say-Again` (all profiles). Restart vatSys.

Only install it once: if vatSys finds two copies, the second disables itself and says where both are.

**From source (development):**

```powershell
powershell -ExecutionPolicy Bypass -File .\install.ps1            # all profiles: vatSys\bin\Plugins\AFVReplay (asks for admin)
powershell -ExecutionPolicy Bypass -File .\install.ps1 -Profile   # current profile only, no admin
powershell -ExecutionPolicy Bypass -File .\install.ps1 -Uninstall
```

`-ExecutionPolicy Bypass` applies to that one run only. It's needed when Windows is set to block scripts, and it doesn't change the system setting. Close vatSys before installing, because it locks the plugin DLL while running. Then start vatSys again, since plugins only load at startup.

## Releasing

Releases are published automatically. In a PR, set `<Version>` in `src/AFVReplay/AFVReplay.csproj` and add a `## v<version>` section to `CHANGELOG.md`. When it's merged into `main`, the [Release workflow](.github/workflows/release.yml) builds and tests it against vatSys from the official installer. It then publishes **Say Again v\<version>**, tagged `v<version>`, with `Say-Again-v<version>.zip` attached and that CHANGELOG section as the notes. The release is marked latest and isn't a pre-release, since the launcher reads the latest release. Merges that don't change the version release nothing. On a PR, the workflow does the same build, test and packaging as a dry run, so problems show up before the merge.

The DLL's file version is what the launcher compares to decide an update is available. To build the zip by hand:

```powershell
powershell -ExecutionPolicy Bypass -File .\release.ps1   # artifacts\Say-Again-v<version>.zip
```

## Tests

```powershell
dotnet build tests\AFVReplay.Tests -c Release
.\tests\AFVReplay.Tests\bin\Release\net472\AFVReplay.Tests.exe
```

The harness loads vatSys's own DLLs (x86) and drives the **real AFV receive pipeline** with Opus packets at real AFV pacing. It covers: the bridge matching the installed vatSys, splitting, blips, stuck-mic splitting, two frequencies at once, duplicate-transceiver collapse, receivers being added/removed, unhook restoring AFV, live audio unchanged by the tap, replay level matching live, replay key repeating the newest call (own transmissions skipped), stop on new call, time-stretch length/pitch/level, replay speed, the VSCS grid placement, Say Again table-order playback (previous/next, pause/resume, progress), coord utterance cutting (noise, frequency loopback and blips ignored, line hang-up), the 10 min coord cap, one replay at a time, coord end to end through vatSys's real Mumble client objects (coord replay level matches live), the Tx Hum through vatSys's real mic mixer (each harmonic's level, nothing in between, click-free, voice unchanged, removed on unhook), expiry/wiping, Pause Media timing (pause once, hold through short gaps, resume after quiet or when switched off), Duck Discord timing (amount, hold through short gaps, restore after the delay, when switched off and on shutdown), Handoff Alert (handoff in, repeats, accepted, withdrawn/refused, plans disappearing, switching on mid-handoff, refusal message, tones built in vatSys's own sound format, the Setup-page button's place), settings, and reading vatSys's key-binding format.

**Not covered offline** (needs vatSys running): the VSCS button with real frequencies drawn beside it, how sped-up speech sounds, the Keyboard window row, DirectInput key polling, the menu/window, and real network audio.

## First live test checklist

1. Install, start vatSys, connect (Sweatbox has no AFV voice, so use the live network).
2. Say Again → Settings: the status should read "Listening: N receivers".
3. *Settings → Keyboard*: "Replay Last" and "Replay Coord" should appear under Quick Text. Set a key and confirm PTT still works afterwards.
4. Let a few calls come in on two frequencies. Check the list shows the right callsign/frequency, then press the key: it plays the newest call, and pressing again repeats it.
5. Open a hotline or coldline and have the other controller talk. A "Coord" row should appear for each thing they say, and the Replay Coord key or the COORD button should replay it in your coord audio.
6. Open Say Again (under Group). Step with Next/Previous, pause and resume, watch the progress bar; open Settings and try 1.25x and 1.5x speed. Switch page during a replay: Say Again shows who/where; right click stops.
7. Key PTT during a replay; it should stop. Disconnect; the list should empty.
8. Settings → Alerts → Handoff Alert On (or the Handoff Alert button on the VSCS Setup page). Have a controller hand a track to you: rising tone, repeating until you accept. Hand one off: falling tone when accepted, flat tone if refused.
9. Any problem shows in the vatSys error window under "Say Again".

## Layout

```
src/AFVReplay/
  ReplayPlugin.cs          entry point (MEF IPlugin), wiring, privacy wipes
  ReplayController.cs      replay key: most recent call, pause/resume or repeat after finished
  ReplaySettings.cs        preferences only
  Audio/                   tap, recorder, finalizer (dedupe + Opus), store, player, hook
  Handoff/                 Handoff Alert: tracker (the rules), monitor (vatSys side), tones
  Input/                   vatSys key-binding format, DirectInput poller
  UI/                      Keyboard window rows, VSCS Say Again button and page
  VatSys/VatSysBridge.cs   every vatSys/AFV internal in one place
tests/AFVReplay.Tests/     offline harness
```

## Privacy note (shown to users)

Calls are kept in memory only and never saved. They are deleted after the retention times (counted from when you turn AFK off, for calls made while AFK), on disconnect, and when vatSys closes. Your own voice is kept only while PTT is held or a line is open.

## Credits

Handoff Alert is Matt's ([mattk04/vatsys-handoff-alert](https://github.com/mattk04/vatsys-handoff-alert)), merged into Say Again with his agreement.

One sound effect is "Duck Quack - Sound Effect (HD)" by [Tabby+Gus.](https://freesound.org/people/Tabby+Gus./sounds/515408/) on Freesound (CC0).
