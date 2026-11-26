# Hephaestus Grid Hex

Hephaestus Grid Hex is a part of the Hephaestus framework. It is the hexagonal grid kind for
[Hephaestus Grid](https://github.com/serhii-chechui/HephaestusGrid): hex math, layouts and a ready-to-use
`HexGridSurface` component. Rendering, pathfinding and highlights come from Hephaestus Grid.

## Features

- `HexGridLayout` — `IGridLayout` for regular hexagons in flat-top or pointy-top orientation, with a
  `VerticalScale` that squashes the grid along Y. Below 1 the hexes read as lying on a floor in a side-view or
  three-quarter camera (0.5 is close to the classic isometric look).
- `HexCoordinates` — axial coordinates (`GridCoord.X = q`, `GridCoord.Y = r`): six directions, distance,
  rounding, offset (odd-q / odd-r) ↔ axial conversion.
- `HexGridShapes` — rectangle (on screen) and hexagon cell sets.
- `HexGridSurface` — a rectangular hex grid whose lower-left corner sits at the transform's origin;
  `FitToSize(size)` picks the column and row counts that fill an area.

## Installation

```json
{
  "scopedRegistries": [
    {
      "name": "WTFGames",
      "url": "https://upm.wtfgames.com.ua/",
      "scopes": ["com.wtfgames.hephaestus"]
    }
  ],
  "dependencies": {
    "com.wtfgames.hephaestus.grid.hex": "1.0.0"
  }
}
```

`com.wtfgames.hephaestus.grid` is pulled in as a dependency.

## Usage

1. *Add Component → Hephaestus → Grid → Hex Grid Surface* and a `GridRenderer` on the same GameObject.
2. Set orientation, cell size, vertical scale and the column/row counts (or call `FitToSize`).
3. Place the GameObject at the lower-left corner of the floor area.

```csharp
surface.FitToSize(new Vector2(floorWidth, floorDepth));
var cell = surface.WorldToCell(player.position);
var neighbours = new List<GridCoord>();
surface.Map.GetNeighbours(cell, neighbours, walkableOnly: true);
```

## Requirements

- Unity 2022.3 or newer.
- `com.wtfgames.hephaestus.grid` 1.0.0.

## License

Copyright (C) 2026-2026 Serhii Chechui (WTFGames).

Hephaestus Grid Hex is free software: you can redistribute it and/or modify it under the terms of the GNU General
Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option)
any later version (`GPL-3.0-or-later`). See [LICENSE.md](LICENSE.md) for the full text.
