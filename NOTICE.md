# Notice and provenance

This repository contains patched files from MediaPortal 1.39:

- Upstream: <https://github.com/MediaPortal/MediaPortal-1>
- Upstream tag: `Release_1.39.0`
- Path: `mediaportal/WindowPlugins/GUIWikipedia`
- Licence: GNU GPL v3 (see `LICENSE`)

Patched files:

- `Source/GUIWikipedia.cs`
- `Source/WikipediaArticle.cs`
- `Source/WikipediaImage.cs`

The remaining build files (`Properties/AssemblyInfo.cs`, `SolutionInfo.cs`,
`Wikipedia.gif`, `WikipediaDisabled.gif`) are taken from the same upstream tag.

Changes:

- image URL resolution through the MediaWiki API
- protocol-relative URL and HTML entity handling
- rendered thumbnails instead of raw SVG
- descriptive user agent
- safe local file names and atomic downloads
- caption cleanup
- control 5 changed to `textboxscrollup`

The plugin assembly is built from these sources. The skin files are patched
copies of the stock layouts; only the image-description control was changed.
