<p align="center">
  <img src="docs/img/mark.png" alt="Mandelbrot Screensaver" width="108">
</p>

<h1 align="center">Mandelbrot Screensaver</h1>

<p align="center">A slow, endless dive into the Mandelbrot set, drawn live on your graphics card. A Windows screensaver.</p>

<p align="center">
  <a href="LICENSE"><img alt="Licence" src="https://img.shields.io/badge/licence-Apache--2.0-blue"></a>
  <img alt="Windows" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078d4">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10-512bd4">
  <img alt="OpenGL" src="https://img.shields.io/badge/OpenGL-3.3-5586a4">
  <a href="https://github.com/dotnet/Silk.NET"><img alt="Silk.NET" src="https://img.shields.io/badge/Silk.NET-2.23-555"></a>
</p>

<p align="center">
  <a href="https://github.com/ZachBovard/MandelbrotScreensaver/releases/latest"><img alt="Download for Windows" src="https://img.shields.io/badge/Download-for%20Windows-2ea043?style=for-the-badge&logo=windows&logoColor=white"></a>
  <a href="https://youtu.be/CQIr2egZIrM"><img alt="Watch it on YouTube" src="https://img.shields.io/badge/Watch%20it-on%20YouTube-ff0000?style=for-the-badge&logo=youtube&logoColor=white"></a>
</p>

<p align="center">
  <img src="docs/img/hero.png" alt="The Seahorse spiral, in the Twilight colors" width="100%">
</p>

Every frame is computed fresh by a shader. Nothing is a video or a picture. It zooms into a detailed spot on the
edge of the set for a few minutes, fades to black and dives again, with colors that drift slowly as it goes.

## 🧭 Start here

| You want to | Do this | Time |
|---|---|---|
| Install it | [Build and install](#%EF%B8%8F-build-and-install): one block of commands | 5 min |
| Change how it looks | Screen Saver Settings → **Settings…** ([what's in it](#%EF%B8%8F-settings)) | 1 min |
| Fix a stutter or a black screen | [Laptops, docks and graphics chips](#-laptops-docks-and-graphics-chips) | 5 min |
| Report something | [Open an issue](https://github.com/ZachBovard/MandelbrotScreensaver/issues/new/choose) | 5 min |

## ▶️ Build and install

**The easy way:** download `MandelbrotScreensaver-Setup-<version>.exe` from
[the latest release](https://github.com/ZachBovard/MandelbrotScreensaver/releases/latest) (under **Assets**) and run
it. It needs nothing else installed, puts the screensaver where Windows looks for one, and can open Screen Saver
Settings with it selected. Uninstall it from Settings → Apps like anything else.

> [!NOTE]
> **Windows will warn you because it's new.** The installer isn't code-signed yet, so Windows shows
> **"Windows protected your PC"**. Click **More info → Run anyway**. Your browser may also ask whether to keep the
> download: choose **Keep**. The source for everything in it is right here in this repo.

**From the source:** you need Windows 10 or 11, [Git](https://git-scm.com) and the .NET 10 SDK. Install the SDK once:

    winget install Microsoft.DotNet.SDK.10

Open a new PowerShell window, then run this block. It clones, builds, makes the `.scr` and opens Screen Saver
Settings with it selected:

    cd $env:USERPROFILE
    git clone https://github.com/ZachBovard/MandelbrotScreensaver.git
    cd MandelbrotScreensaver
    dotnet build -c Release
    cd .\bin\Release\net10.0-windows
    Copy-Item .\MandelbrotScreensaver.exe .\MandelbrotScreensaver.scr -Force
    rundll32.exe desk.cpl,InstallScreenSaver "$PWD\MandelbrotScreensaver.scr"

Set the **Wait** time and press **OK**. Windows runs the screensaver from that folder, so leave it where it is.

**To update later:**

    cd $env:USERPROFILE\MandelbrotScreensaver
    git pull
    dotnet build -c Release
    Copy-Item .\bin\Release\net10.0-windows\MandelbrotScreensaver.exe .\bin\Release\net10.0-windows\MandelbrotScreensaver.scr -Force

**To try it without waiting:** `.\MandelbrotScreensaver.exe /s` from the build folder. Any key, click, scroll or a
real mouse move ends it (moves in the first second are ignored).

## ⚙️ Settings

Open them from Screen Saver Settings → **Settings…**, or run `MandelbrotScreensaver.exe` with no arguments. They are
kept per user, in `HKEY_CURRENT_USER\Software\MandelbrotScreensaver`.

| Setting | Choices | Default |
|---|---|---|
| **Screens** | Main monitor only (others go black) · All monitors | Main monitor only |
| **Zoom speed** | Slow (about 6 min per dive) · Normal (about 3½) · Fast (about 2½) | Normal |
| **Detail** | Low · Normal · High: how hard it works to keep deep edges sharp | Normal |
| **Colors** | Twilight · Ember · Sea Glass · Aurora · Silver · Neon | Twilight |
| **Zoom into** | A random spot each time, or one of the seven spots below | Random |

**Defaults** in the dialog puts everything back.

## 🎨 Colors

| Twilight | Ember | Sea Glass |
|:--:|:--:|:--:|
| <img src="docs/img/palette-twilight.png" width="280" alt="Twilight"> | <img src="docs/img/palette-ember.png" width="280" alt="Ember"> | <img src="docs/img/palette-seaglass.png" width="280" alt="Sea Glass"> |

| Aurora | Silver | Neon |
|:--:|:--:|:--:|
| <img src="docs/img/palette-aurora.png" width="280" alt="Aurora"> | <img src="docs/img/palette-silver.png" width="280" alt="Silver"> | <img src="docs/img/palette-neon.png" width="280" alt="Neon"> |

All six show the same spot at the same depth. The colors keep drifting while it runs, so no two dives look quite alike.

## 🔭 Where it dives

Seven spots on the edge of the set where the detail never runs out: **Seahorse Valley**, the **Seahorse spiral**, the
**Top spiral**, the **Dendrite branch**, the **Left-side spiral**, the **Lower filaments** and the **Right-side
spirals**. A truly random point is usually plain black or one flat color, so it picks from these.

| Dendrite branch, Twilight | Lower filaments, Neon |
|:--:|:--:|
| <img src="docs/img/spot-dendrite.png" width="420" alt="Dendrite branch"> | <img src="docs/img/spot-filaments.png" width="420" alt="Lower filaments"> |

## 💻 Laptops, docks and graphics chips

It runs smoothly when a real graphics card does the drawing. On a laptop with two graphics chips (an Intel chip plus an
NVIDIA one), Windows often hands it to the weaker Intel chip:

| You see | Do this |
|---|---|
| A stutter, and Task Manager shows the **Intel** GPU busy | Settings → System → Display → **Graphics** → add `MandelbrotScreensaver.exe` **and** `MandelbrotScreensaver.scr` → **High performance**. |
| A back-and-forth judder on monitors plugged into a **USB dock** (DisplayLink) | Keep **Screens** on *Main monitor only*. The fractal stays off the dock's screens and they just go black. |
| A stutter at **High** detail | Use *Normal* or *Low* detail. |

The program also loads NVIDIA's `nvapi64.dll` before it opens its window, which on most NVIDIA laptops asks the
driver for the GeForce. It does nothing on a PC without NVIDIA.

## 🔍 How it works

- **One triangle, one shader.** A single triangle covers the screen and a GLSL fragment shader works out the
  Mandelbrot set for every pixel, every frame, with a smooth (fractional) escape count so the colors don't band.
- **The zoom is kept in double precision.** The zoom depth is counted on the CPU in `double` and handed to the GPU, so
  the motion stays smooth however long it has been running.
- **More detail the deeper it goes.** The number of iterations grows with the zoom (about 300 to 1,500 on *Normal*),
  so deep edges stay sharp without slowing the wide view.
- **It fades between dives.** At the end of a dive it fades to black and comes back at the wide view, instead of
  snapping.

Four files: `Program.cs` (the window and the shader), `Settings.cs` (what's saved), `SettingsForm.cs` (the dialog) and
`Presets.cs` (the speeds, detail levels, colors and spots).

**Releases** are built by GitHub Actions (`.github/workflows/release.yml`): pushing a version tag publishes one
self-contained file, wraps it in an [Inno Setup](https://jrsoftware.org/isinfo.php) installer
(`installer/MandelbrotScreensaver.iss`) and attaches it to a new release:

    git tag v1.0.0
    git push origin v1.0.0

The installer installs silently with `/VERYSILENT /SUPPRESSMSGBOXES /NORESTART`.

## 🤝 Taking part

Ideas, fixes, a new color scheme or a spot worth diving into are all welcome: [CONTRIBUTING.md](CONTRIBUTING.md) says
how. A new spot or palette goes at the **end** of its list in `Presets.cs`, because the settings store each choice by
its position.

## ⚖️ Licence and credits

Licence: Apache-2.0 ([LICENSE](LICENSE)). © 2026 Zachary Bovard.

Built with [Silk.NET](https://github.com/dotnet/Silk.NET) (MIT) on [.NET](https://dotnet.microsoft.com) (MIT). The
pictures in this README were made from the same math the screensaver's shader uses.
