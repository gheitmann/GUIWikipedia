# Wikipedia skinning

Window ID: **4711**

| Control | Type | Purpose |
|---:|---|---|
| 10 | button | Search |
| 11 | button | Select local Wikipedia |
| 14 | button | Back to article text (image view) |
| 12 | button | Linked articles |
| 13 | button | Images |
| 4 | label | Article title/search term |
| 5 | **fadelabel** | Image description (`#GUIWikipedia.ImageDescription`) |
| 20 | textbox | Article text |
| 25 | image | Article image |

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

## Notes

- Control 5 should be a `fadelabel` bound to `#GUIWikipedia.ImageDescription`.
  The plugin writes the caption into a `GUIFadeLabel` or, for older skins, into
  a `GUITextScrollUpControl`; a plain `label` is rejected.
- Keep the control IDs and types unchanged. The plugin binds them with
  `SkinControl` attributes.
- The stock DefaultWideHD skin has controls 4 and 5 commented out; this
  repository activates them.
- Titan, Apollo and MayaHD stock skins use a `label` for control 5; this
  repository converts only the control whose description is
  `Image description`.
- The generic fallback uses `Wikipedia_background.png` and standard
  `font12`/`font16`; it is installed with `GenericSkinFile`/`NeverOverwrite`,
  so dedicated skin files win.

## Included layouts

- `Skins\DefaultWideHD\wikipedia.xml` (primary)
- `Skins\Backdrop\wikipedia.xml`
- `Skins\Titan\wikipedia.xml`
- `Skins\Apollo\wikipedia.xml`
- `Skins\MayaHD\wikipedia.xml`
- `Skins\Generic\wikipedia.xml` (fallback for other skins)
