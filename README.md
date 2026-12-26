# Wikipedia plugin for MediaPortal 1.39

Standalone patched **GUIWikipedia** window plugin for MediaPortal 1.39. The
plugin is independent of any skin project. **DefaultWideHD is the primary
skin**; the maintained 1.39 skins own their `wikipedia.xml` layouts (Titan,
Apollo, Backdrop, MayaHD and all other maintained skins ship them).

The plugin is built from the MediaPortal 1.39 source
(`mediaportal/WindowPlugins/GUIWikipedia`) with the image and caption fixes
documented in the original Backdrop investigation. The assembly version stays
**1.39.0.0** because the plugin uses `CompatibleVersion("Own")`; MediaPortal
1.39 rejects a plugin whose assembly version is newer than `MediaPortal.exe`.

## Fixes

- Image URLs are resolved through the MediaWiki API instead of scraping the
  file description page.
- Protocol-relative URLs and HTML entities are normalised.
- Rendered thumbnails are preferred, so SVG article images become PNG.
- A descriptive user agent is used; Wikimedia no longer rejects the request
  with HTTP 429.
- Local image names are sanitised; downloads go to a temporary file and are
  moved into place.
- Image captions are cleaned of wiki markup and nested links.
- Control 5 is a `fadelabel` bound to `#GUIWikipedia.ImageDescription`; older
  skins with a `textboxscrollup` on control 5 keep working.

## Install

The release page provides an MPE1 (recommended) and a portable ZIP.

1. Close MediaPortal.
2. Install `GUIWikipedia-1.39.0.8.mpe1`. It installs only
   `Plugins\Windows\GUIWikipedia.dll`.
3. Use a skin that provides `wikipedia.xml` (Titan, DefaultWideHD, Apollo,
   Backdrop, MayaHD and the other maintained MediaPortal 1.39 skins do;
   third-party skins can add their own layouts using the control contract in
   `SKINNING.md`).
4. Start MediaPortal and open Wikipedia.

A manual ZIP install is included for users who prefer to copy files.

If a previous build was already loaded, remove its entry from
`%ProgramData%\Team MediaPortal\MediaPortal\IncompatiblePlugins.xml` before
installing this build.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

Requires Windows, .NET Framework 4.x and an installed MediaPortal 1.39.
The build writes `dist\GUIWikipedia-1.39.0.8-AnyCPU.zip` and
`dist\GUIWikipedia-1.39.0.8.mpe1` plus SHA256 files.

## Version

- Package: `1.39.0.8` (the package ships only `Plugins\Windows\GUIWikipedia.dll`,
  no `%Skin%` files; the window layout is maintained in the skin projects)

## Test

```powershell
.\Tests\test.ps1 -Live
```

The harness compiles against the built plugin and the installed MediaPortal
assemblies, fetches a German Wikipedia article and downloads its first image.
Without `-Live` it only compiles the harness. See `VALIDATION.md` for the
recorded live API and MPE1 install evidence.

## Background

The original investigation is documented in
[`docs/WIKIPEDIA-PLUGIN-FIX.md`](docs/WIKIPEDIA-PLUGIN-FIX.md).

## Licence

GNU GPL v3. See `LICENSE` and `NOTICE.md`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (GUIWikipedia, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![GUIWikipedia - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![GUIWikipedia - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![GUIWikipedia - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![GUIWikipedia - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
