#!/bin/zsh
# Builds MandelbrotScreensaver.saver for Apple silicon and Intel Macs.
# Needs Xcode (or its Command Line Tools). Usage:
#   ./build.sh [version]                  # ad-hoc signed, for your own Mac
#   SIGN_IDENTITY="Developer ID Application: …" ./build.sh 1.0.2   # for release
set -euo pipefail
cd "$(dirname "$0")"

VERSION="${1:-1.0.2}"
OUT="build/MandelbrotScreensaver.saver"

rm -rf build
mkdir -p "$OUT/Contents/MacOS" "$OUT/Contents/Resources"
sed "s/__VERSION__/$VERSION/g" Info.plist > "$OUT/Contents/Info.plist"
cp Resources/* "$OUT/Contents/Resources/"     # thumbnail shown in System Settings
# Newer macOS reads the thumbnail from a compiled asset catalog (Assets.car).
xcrun actool Assets.xcassets --compile "$OUT/Contents/Resources" \
  --platform macosx --minimum-deployment-target 12.0 \
  --output-partial-info-plist build/assets-info.plist > /dev/null \
  || echo "Note: actool (full Xcode) not found; skipped the asset catalog"

for arch in arm64 x86_64; do
  swiftc -O -swift-version 5 \
    -target "$arch-apple-macos12.0" \
    -module-name MandelbrotScreensaver \
    -emit-library -o "build/MandelbrotScreensaver-$arch" \
    Sources/*.swift \
    -framework ScreenSaver -framework Metal -framework MetalKit \
    -framework AppKit -framework QuartzCore
done

lipo -create build/MandelbrotScreensaver-arm64 build/MandelbrotScreensaver-x86_64 \
  -output "$OUT/Contents/MacOS/MandelbrotScreensaver"

if [[ -n "${SIGN_IDENTITY:-}" ]]; then
  codesign --force --options runtime --timestamp --sign "$SIGN_IDENTITY" "$OUT"
else
  codesign --force --sign - "$OUT"     # ad-hoc: fine on the Mac that built it
fi

echo "Built $OUT (version $VERSION)"
