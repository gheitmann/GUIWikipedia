# Validation 1.39.0.5

Date: 2026-12-09

## Build

- `build.ps1` with MediaPortal 1.39 installed.
- `GUIWikipedia.dll`: assembly version `1.39.0.0`, processor architecture
  `MSIL` (AnyCPU).
- `Wikipedia.GUIWikipedia` type loads with the installed MediaPortal
  assemblies.
- MPE1: 8 files, 8 unique entries, `PlatformCompatibility=AnyCPU`,
  MediaPortal dependency `1.39.0.0`â€“`1.99.0.0`.

## Caption fix

`Tests/test.ps1 -Live -Title "caption:..."` with a nested-link caption:

```text
CAPTION: Churfürstliche Residenzstadt Berlin und Cöln, um 1645 (Kuperstich von Matthäus Merian)
```

The closing `)` is restored after the parser cuts at the inner `]]`.

## Live Wikipedia tests

`Tests/test.ps1 -Live` against the live German Wikipedia:

```text
TITLE: Berlin
TEXT LENGTH: 119094
IMAGES: 63
IMAGE SIZE: 1280x853
```

SVG image check:

```text
IMAGE NAME: Flag of Germany.svg
IMAGE FILE: ...\thumbs\wikipedia\Flag of Germany.png
IMAGE SIZE: 1280x768
```

The API request, thumbnail selection, safe local file name, download and
System.Drawing decode all succeeded.

## Skin validation

All included skin XML files parse as XML. The patched control is limited to
the control whose description is `Image description`; other controls with the
same ID are unchanged.

## MPE1 installation

`MpeInstallTest.exe` installed `GUIWikipedia-1.39.0.5.mpe1` into an isolated
target:

```text
name=GUIWikipedia
version=1.39.0.4
platform=True
installable=8
files=8
dependency=True
step: install
step: installed
```

The target contains `plugins\Windows\GUIWikipedia.dll`, the dedicated
DefaultWideHD/Backdrop/Titan/Apollo/MayaHD skin files and the generic fallback.
The test tool's `MISS` lines are hardcoded WorldClock expectations and do not
belong to this package.

## x64 client load

The isolated MediaPortal 1.39 x64 client logged:

```text
PluginManager: '...\plugins\windows\GUIWikipedia.dll' file version: 1.39.0.0
```

## Not yet verified

- Interactive opening of window 4711 in the running x64 client.
- Visual layout on DefaultWideHD and the optional skins.

