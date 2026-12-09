# GUIWikipedia 1.39.0.5

Caption fix for images whose description contains a nested wiki link.

## Fix

A caption such as

```text
Churfürstliche Residenzstadt Berlin und Cöln, um 1645
(Kuperstich von [[Matthäus Merian]])
```

lost its closing `)` because the article parser stops at the inner `]]`.
`CleanDescription` now balances open and closed parentheses after removing the
wiki markup, so the caption ends with `Merian)` again.

## Verified

- `GUIWikipedia.dll` assembly version `1.39.0.0`, MSIL/AnyCPU (required by
  `CompatibleVersion("Own")` for MediaPortal 1.39).
- Caption test with the nested-link example: PASS, closing `)` restored.
- Live German Wikipedia `Berlin`: article parsed, 63 images, thumbnail
  downloaded at 1280x853.
- MPE1: 8 files, AnyCPU, install/uninstall metadata verified.

## Install

Use `GUIWikipedia-1.39.0.5.mpe1` or the ZIP. Close MediaPortal before
installing. The assembly version stays `1.39.0.0`; the package revision is
`1.39.0.5`.
