using System.Collections.Generic;

namespace WTFGames.Hephaestus.Grid.Hex
{
    /// <summary>Common sets of hex cells, in axial coordinates.</summary>
    public static class HexGridShapes
    {
        /// <summary>
        /// A block of <paramref name="columns"/> x <paramref name="rows"/> hexes that forms a rectangle on screen.
        /// Offset cell (0, 0) is at the local origin.
        /// </summary>
        public static IEnumerable<GridCoord> Rectangle(int columns, int rows, HexOrientation orientation)
        {
            for (var row = 0; row < rows; row++)
            {
                for (var column = 0; column < columns; column++)
                {
                    yield return HexCoordinates.OffsetToAxial(column, row, orientation);
                }
            }
        }

        /// <summary>A large hexagon of hexes around (0, 0); radius 0 is a single cell.</summary>
        public static IEnumerable<GridCoord> Hexagon(int radius)
        {
            for (var q = -radius; q <= radius; q++)
            {
                var rMin = System.Math.Max(-radius, -q - radius);
                var rMax = System.Math.Min(radius, -q + radius);
                for (var r = rMin; r <= rMax; r++)
                {
                    yield return new GridCoord(q, r);
                }
            }
        }
    }
}
