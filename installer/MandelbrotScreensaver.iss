; Installer for Mandelbrot Screensaver (Inno Setup 6.3 or later, or 7).
;
; Build: publish the app first (see .github/workflows/release.yml), then
;   ISCC.exe /DAppVersion=1.0.0 installer\MandelbrotScreensaver.iss
;
; Silent install (Microsoft Store and winget use this):
;   MandelbrotScreensaver-Setup-1.0.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
;
; The screensaver itself goes into System32, which is where Windows looks
; for screensavers, so it shows up in Screen Saver Settings for every user.

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

#define AppName "Mandelbrot Screensaver"
#define AppRepo "https://github.com/ZachBovard/MandelbrotScreensaver"

[Setup]
; Keep this AppId the same forever: it is how upgrades find the old install.
AppId={{D49984FF-2876-4DD4-B178-50B9EBB3BC20}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=Zachary Bovard
AppPublisherURL={#AppRepo}
AppSupportURL={#AppRepo}/issues
AppUpdatesURL={#AppRepo}/releases
AppCopyright=© 2026 Zachary Bovard
VersionInfoVersion={#AppVersion}
DefaultDirName={autopf}\{#AppName}
DisableDirPage=yes
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
OutputDir=Output
OutputBaseFilename=MandelbrotScreensaver-Setup-{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\app.ico
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
UninstallDisplayName={#AppName}
UninstallDisplayIcon={sys}\MandelbrotScreensaver.scr
CloseApplications=yes

[Files]
; The published app is one self-contained .exe; as a screensaver it is just renamed .scr.
Source: "..\publish\MandelbrotScreensaver.exe"; DestDir: "{sys}"; DestName: "MandelbrotScreensaver.scr"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion

[Run]
Filename: "{sys}\rundll32.exe"; Parameters: "desk.cpl,InstallScreenSaver ""{sys}\MandelbrotScreensaver.scr"""; Description: "Open Screen Saver Settings with it selected"; Flags: postinstall skipifsilent nowait
