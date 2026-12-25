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

## Layouts

The `wikipedia.xml` layouts are maintained by the skin projects, not by this
plugin repository or its packages. Titan, DefaultWideHD, Apollo, Backdrop,
MayaHD and the other maintained MediaPortal 1.39 skins ship their layouts;
third-party skins can add their own layouts using the control contract below.

## Notes

- Control 5 should be a `fadelabel` bound to `#GUIWikipedia.ImageDescription`.
  The plugin writes the caption into a `GUIFadeLabel` or, for older skins, into
  a `GUITextScrollUpControl`; a plain `label` is rejected.
- Keep the control IDs and types unchanged. The plugin binds them with
  `SkinControl` attributes.
- The stock DefaultWideHD skin has controls 4 and 5 commented out; the
  maintained DefaultWideHD skin in the MediaPortal-1 repository activates them.
- Titan, Apollo and MayaHD stock skins use a `label` for control 5; the
  maintained skins use a `fadelabel`.
