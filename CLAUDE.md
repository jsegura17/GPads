# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

GPads is a **.NET MAUI Blazor Hybrid** app (primary target **Android**) — background "pads" for pianists. The user taps a pad for a key, an mp3 loops seamlessly underneath, and they play over it on a real piano or the built-in virtual keyboard. Original spec: `Docs/PromptApp.md` (Spanish).

The project was scaffolded with `dotnet new maui-blazor` and targets **.NET 10** (`net10.0-android` etc.). The spec text says .NET 8, but only the .NET 10 SDK + workloads are installed on this machine; net10 is used throughout.

## Build / run

```powershell
dotnet build -f net10.0-android -c Debug      # compile for Android
dotnet build -t:Run -f net10.0-android        # build + deploy + run on connected device/emulator
dotnet publish -f net10.0-android -c Release  # produce APK/AAB
```

There is no test project. UI is exercised by running on a device/emulator (`adb devices` to list).

**Workload prerequisite:** MAUI Blazor requires the `wasm-tools` workload in addition to the platform workloads. If a build fails with `NETSDK1147` asking for `wasm-tools`, install it from an **elevated** PowerShell: `dotnet workload install maui wasm-tools`. The MSI installer requires Administrator rights.

## Architecture — the two audio engines

This is the key thing to understand. GPads runs **two independent audio paths**, by design:

1. **Pads → native audio.** `Services/PadPlayerService.cs` (registered singleton in `MauiProgram.cs`) plays the mp3s through **Plugin.Maui.Audio** (`IAudioManager` / `IAudioPlayer`). It enforces the "only one pad at a time, looped" rule, owns the pad volume, and raises `StateChanged` so Blazor UI re-renders. Blazor components get it via constructor injection (`@inject PadPlayerService`).

2. **Piano → Web Audio in the WebView.** `wwwroot/js/piano.js` (global `window.gpadsPiano`) synthesizes notes with the Web Audio API (oscillators + ADSR envelope — no samples). `Components/PianoKeyboard.razor` only **renders** the keys (white keys in flow, black keys absolutely positioned by computed `left%`) and calls `gpadsPiano.attach(element)` once. The JS owns pointer handling so multitouch + per-finger velocity work reliably inside the Android WebView — this is why piano input is *not* wired through Blazor `@onpointer*` events.

`Home.razor` is the only page; it bridges the two: pad sliders write `PadPlayerService.Volume`, the piano slider and crossfader call `gpadsPiano.setVolume` via `IJSRuntime`. The first pad tap also calls `gpadsPiano.resume()` to satisfy the WebView autoplay-gesture policy.

### Why the split matters when editing
- Pad playback bugs / lifecycle / looping → C# in `PadPlayerService.cs` and `App.xaml.cs`.
- Piano sound, multitouch, velocity → JavaScript in `wwwroot/js/piano.js`. Don't try to move piano input into Blazor event handlers; the WebView multitouch story is the reason it lives in JS.

## Pad catalog & assets

- The 12 pads are a static list in `Models/Pad.cs` → `PadCatalog.All`. Each `Pad` carries `Id`, `MajorKey`/`MinorKey`, `FileName`, and a neon `NeonColor` (used as the `--neon` CSS custom property in `PadButton`).
- mp3s live in `Resources/Raw/Pads/`. The `.csproj` packs them via `MauiAsset Include="Resources\Raw\**" LogicalName="%(RecursiveDir)%(Filename)%(Extension)"`, so the runtime path is **`Pads/<filename>`** — that exact string (including any stray space before `.mp3`) is what `Pad.FileName` must contain and what `FileSystem.OpenAppPackageFileAsync` opens. The filenames are inconsistent (some have a trailing space); always copy them verbatim.
- To add a pad: drop the mp3 in `Resources/Raw/Pads/` and add a `PadCatalog` entry — no `.csproj` change needed (the glob covers it).

## Lifecycle

`App.xaml.cs` receives `PadPlayerService` by DI and hooks the `Window.Stopped` / `Window.Resumed` events to `Pause()` / `Resume()` the active pad when the app is minimized/restored.

## Conventions

- Code comments and user-facing strings are in **Spanish** (the project's language); keep that consistent.
- Styling is component-scoped `*.razor.css` (PadButton, PianoKeyboard, Home) plus the global dark/neon theme in `wwwroot/app.css`. Neon colors are driven through the `--neon` CSS variable using `color-mix` for glows.
- The template's sample pages (Counter/Weather/NavMenu) were deleted; only `Home` and `NotFound` remain under `Components/Pages`.
