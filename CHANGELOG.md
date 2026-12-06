# Changelog

## 1.0.3

- `FixLockedLevels` now also works with the game's own foundation brush, not only with area painting. Before, a locked spot could only be lowered by restoring the terrain first.
- Fixed an error in the game's restore brush ("Index was outside the bounds of the array" in `ComputeRestoreTerrainReform`) when the 20x20 brush of Galactic Scale was used after area painting had restored terrain on the same planet.

## 1.0.2

- New `FixLockedLevels` setting (off by default, **Ctrl+L** in game): on planets that build by height, a spot once covered with foundation a level higher stayed a step above the foundation around it, and no brush could bring it down. With the setting on, painting lowers such spots to the new foundation.

## 1.0.1

- Much faster painting of large areas. The game re-rendered the whole planet's heightmap and recounted its land after every painted block; while painting this now happens at most twice a second and once at the end.
- The blue pending-tile markers are built once per block instead of being rebuilt for every remaining tile several times a second.
- Lighter per-tile checks when an area is confirmed.

## 1.0.0

First release.
