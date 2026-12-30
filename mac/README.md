# Mandelbrot Screensaver for Mac

The same dive, colors, spots and settings as the Windows version, drawn with
Metal. Works on Apple silicon and Intel Macs, macOS 12 or later.

## Build and install (on your Mac)

    cd mac
    ./build.sh
    open build/MandelbrotScreensaver.saver

macOS asks whether to install it for you or for all users. Then pick it in
**System Settings → Screen Saver**; **Options…** opens its settings.

Needs Xcode or the Command Line Tools (`xcode-select --install`).

## Differences from Windows

- **All displays** shows the dive on each display separately (Windows
  stretches one picture across them).
- Settings are kept in macOS's screensaver defaults, not the registry.
