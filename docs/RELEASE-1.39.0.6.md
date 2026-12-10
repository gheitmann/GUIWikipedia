# GUIWikipedia 1.39.0.6

Fix release based on catavolt's skin review in the forum.

## Control 5 is a fadelabel now

The image caption (control id 5, "Image description") was a `textboxscrollup`
in every shipped skin. A single-line caption belongs in a `fadelabel`; the
scroll box forced a marquee and clipped short captions.

- All six skins (Apollo, Backdrop, DefaultWideHD, Generic, MayaHD, Titan) now
  declare `<type>fadelabel</type>` for control 5.
- The unused `<scrollStartDelaySec>` tags were removed.
- The placeholder text `<label>Image description</label>` is replaced by
  `<label>#GUIWikipedia.ImageDescription</label>`.

## Plugin side

Control 5 is no longer typed as `GUITextScrollUpControl`. The plugin now:

- exposes `#GUIWikipedia.ImageDescription` as a skin property, so any skin can
  bind a `fadelabel` to it;
- writes the caption to whichever control the skin provides — `GUIFadeLabel`
  (current skins) or `GUITextScrollUpControl` (older skins keep working).

Old skins with a `textboxscrollup` on control 5 continue to work unchanged.

## Verification

- `Tests/test.ps1 -Live`: article "Berlin" resolves, 1280x853 image fetched.
- Live skin test in MediaPortal 1.39 x64: window 4711 opens with the Backdrop
  skin, no skin-control error and no exception in `MediaPortal.log`.
- MPE1 probe: `installable=8`, `plugins/Windows/GUIWikipedia.dll` and
  `skin/Backdrop/Wikipedia.xml` present after install, clean uninstall.
- All six skin XML files parse.

## Notes

- The assembly version stays 1.39.0.0 because MediaPortal requires
  `CompatibleVersion("Own")`; the package version is 1.39.0.6.
- Skins are installed with the plugin. If you customized `wikipedia.xml`, merge
  the control 5 change manually.
