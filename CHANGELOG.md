# Changelog

## 1.0.5

- Fixed the white selection tiles of area painting disappearing while the mouse stood still.
- The mod's messages can be shown in another language: English (default), Chinese or Turkish, with `Language` in the config file.

## 1.0.4

- Guarded all 5 hotkeys (`Ctrl+D/P/L`, `Ctrl+Shift+D/P`) behind `isRunning && !isLoading && !isPaused && !IsMenuDemo && !VFInput.inputing` so typing in text boxes or sitting in the main menu never triggers actions or rewrites config.
- Prevented `Flush(true)` on unloaded/freed factories during direct Save A → Save B loads (`AbortUnload` + `PlanetRefresh.Discard()` + `factory.planet.data` checks).
- Freed GPU meshes/materials on `OnDestroy()`, when `ShowPendingTiles` is turned off, and when starting a job on a different factory.
- Added `DeliverySlotsTweaks` `architectMode` detection in `Measure()` so architect mode is no longer blocked past 999 tiles.
- Accounted for the extra soil cost/gain delta when `FixLockedLevels` releases locked terrain points (outside sandbox free-soil mode).
- Cached `DeliveryCount()` delegate lookup, reused 900-slot `WithBrush` scratch arrays (eliminating per-block reallocations with larger brushes), skipped `AreaTool.Show` buffer copy when the tile key is unchanged, and guarded `GameReform.Center` against antipodal cancellation.

## 1.0.3

- `FixLockedLevels` now also works with the game's own foundation brush, not only with area painting. Before, a locked spot could only be lowered by restoring the terrain first.
- Fixed an error in the game's restore brush ("Index was outside the bounds of the array" in `ComputeRestoreTerrainReform`) when the 20x20 brush of Galactic Scale was used after area painting had restored terrain on the same planet.

## 1.0.2

- New `FixLockedLevels` setting (off by default, **Ctrl+L** in game): on planets that build by height, a spot once covered with foundation a level higher stayed a step above the foundation around it, and no brush could bring it down. With the setting on, painting lowers such spots to the new foundation.
- Much faster painting of large areas. The game re-rendered the whole planet's heightmap and recounted its land after every painted block; while painting this now happens at most twice a second and once at the end.
- The blue pending-tile markers are built once per block instead of being rebuilt for every remaining tile several times a second.
- Lighter per-tile checks when an area is confirmed.

## 1.0.0

First release.
