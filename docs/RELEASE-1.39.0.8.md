# GUIWikipedia 1.39.0.8

Package cleanup release.

- The MPE1 ships only `Plugins\Windows\GUIWikipedia.dll`; all `%Skin%` entries
  and the bundled `Skins/` tree were removed. The maintained MediaPortal 1.39
  skins own their `wikipedia.xml` layouts.
- The portable ZIP contains the plugin DLL, sources, README, SKINNING, NOTICE
  and LICENSE, without `Skins/`.
- Plugin binary and assembly version (1.39.0.0) are unchanged.
