# Wikipedia plugin image fix

> **Background:** this document records the original investigation. The
> maintained standalone plugin is this repository; DefaultWideHD is its primary
> skin.

The Backdrop skin cannot fix the missing Wikipedia article images: the download
logic lives in MediaPortal's `GUIWikipedia` window plugin. This note records the
cause, the patch and how the patched assembly was built.

## Root causes

`WikipediaImage.GetImageUrl()` downloaded the file description page and extracted the
first `href` after `class="fullImageLink"`. Two independent problems broke that:

1. Modern Wikipedia returns a protocol-relative URL
   (`//upload.wikimedia.org/...`). `WebClient.DownloadFile` cannot resolve a URL
   without a scheme and throws before writing any bytes.
2. The request used a spoofed Internet Explorer 6 user agent. Wikimedia rejects such
   automated page requests with **HTTP 429** ("We suspect this request is automated").
   The article export still worked, which is why text appeared but images did not.

## Patch

`WikipediaImage.cs` and the user agent in `WikipediaArticle.cs`:

- image URLs are resolved through the MediaWiki API instead of HTML scraping:

  ```
  https://<wiki-host>/w/api.php?action=query&titles=File:<name>
      &prop=imageinfo&iiprop=url&iiurlwidth=1280&format=json&formatversion=2
  ```

  The rendered `imageinfo[0].thumburl` is preferred, with the direct
  `imageinfo[0].url` as a fallback. Thumbnails are important because MediaPortal
  cannot render SVG: without `iiurlwidth` an SVG article image was downloaded as
  an SVG file and the image control failed. Wikimedia now returns a PNG rendering
  of the same graphic, at 1280 px wide for the 640x360 control.
- the HTML `fullImageLink` parser remains as a fallback for older or third-party
  wikis, including normalisation of `//` and `/` URLs and `&amp;` entities.
- local file names are sanitised before they touch the file system. Article image
  names can contain `?`, `*`, `:`, `"`, `<`, `>` or `|`; .NET's path helpers throw
  on those, so the download never produced a file and the plugin showed "Can't
  display image". Invalid characters are replaced, the stem is limited to 120
  characters, and non-bitmap extensions become `.png` to match the thumbnail.
- all requests use a descriptive user agent with contact information:

  ```
  Backdrop-MediaPortal/1.39 (MediaPortal skin; +https://github.com/gheitmann/Backdrop)
  ```

- downloads go to a temporary file and are moved into place, so an interrupted
  download cannot leave a truncated image that later looks "already downloaded";
  zero-byte cached files are downloaded again.
- the log now prints the resolved URL and the local file name.
- image captions are cleaned before they reach the image menu: nested wiki links
  (`[[Rathaus Pankow]]`), templates, HTML tags and quote markup are removed, and
  partially cut links from the article parser are stripped as well.
- revision 4 changes the caption control from `GUILabelControl` to
  `GUITextScrollUpControl` (skin type `textboxscrollup`), so long descriptions
  wrap and scroll instead of being clipped. The skin and the DLL must be
  installed together; revision 3 cannot bind to the new control type.

## Version constraint

The plugin carries `[assembly: CompatibleVersion("Own")]`. With `Own`,
MediaPortal substitutes the plugin assembly version for both the minimum and the
designed-for version, then rejects the plugin when `MediaPortal.exe` is older than
that. MediaPortal 1.39 reports `1.39.0.0`, so the plugin assembly version must stay
**1.39.0.0**. An intermediate build numbered `1.39.0.1` was therefore rejected at
startup and vanished from the plugin list; it was withdrawn. The thumbnail fixes
ship again as revision 2 with assembly version `1.39.0.0`.

If a newer build has already been loaded once, MediaPortal records it in
`%ProgramData%\Team MediaPortal\MediaPortal\IncompatiblePlugins.xml`. Remove the
Wikipedia entry (or delete the file) before installing the corrected DLL.

## Build

The plugin is compiled from the MediaPortal sources
(`mediaportal/WindowPlugins/GUIWikipedia`) against the installed MediaPortal 1.39
assemblies, AnyCPU:

```
csc /target:library /platform:anycpu /optimize+ /out:GUIWikipedia.dll \
  GUIWikipedia.cs WikipediaArticle.cs WikipediaImage.cs \
  Properties/AssemblyInfo.cs Properties/Resources.Designer.cs SolutionInfo.cs \
  /r:System.dll /r:System.Core.dll /r:System.Data.dll /r:System.Drawing.dll \
  /r:System.Windows.Forms.dll /r:Core.dll /r:Utils.dll /r:Common.Utils.dll \
  /r:plugins/windows/Dialogs.dll
```

## Verification

The revision 3 probe (assembly version 1.39.0.0) was run against the live API with
the installed MediaPortal assemblies. It downloaded a normal raster image and the
SVG map from the "List of cities in Germany by population" article:

```
Wikipedia: Success! Downloaded image metadata.
Wikipedia: URL of the image extracted from the API.
Wikipedia: Local image file: Deutschland_politisch_2010.png
Wikipedia: Success! Image downloaded to Deutschland_politisch_2010.png
  -> C:\ProgramData\Team MediaPortal\MediaPortal\thumbs\wikipedia\Deutschland_politisch_2010.png
     exists=True size=177598

Wikipedia: Local image file: Population_density_of_Germany_by_municipality.png
Wikipedia: Success! Image downloaded to Population_density_of_Germany_by_municipality.png
  -> ...\thumbs\wikipedia\Population_density_of_Germany_by_municipality.png
     exists=True size=2011019
```

Both files were then decoded with `System.Drawing.Image.FromFile`: the first is a
756x998 PNG and the second a 1280x1667 PNG, so MediaPortal receives renderable
bitmaps where the old code produced an SVG or no file at all. The earlier
`en.wikipedia.org` sample (Dario Amodei) also still downloads.

Caption cleanup was checked against the live German "Berlin" article. Entries such
as `Das [[Rathaus Pankow`, `[[Gärten der Welt` and
`Churfürstliche Residenzstadt ... [[Matthäus Merian` came back as
`Das Rathaus Pankow`, `Gärten der Welt` and
`Churfürstliche Residenzstadt ... Matthäus Merian`.

Article search still succeeds. The plugin assembly itself is not yet claimed as
reviewed inside a running MediaPortal session.

## Distribution

The skin package intentionally contains no third-party plugin binaries. The patched
`GUIWikipedia.dll` is distributed separately with the patched sources and this note.
Keep a backup of the original `plugins\windows\GUIWikipedia.dll` before replacing it.
