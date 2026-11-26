using System;
using UnityEngine;

namespace WTFGames.Hephaestus.Grid.Hex
{
    /// <summary>
    /// Axial hex coordinate math. A <see cref="GridCoord"/> on a hex grid holds axial coordinates:
    /// <c>X = q</c>, <c>Y = r</c>, with the implied cube coordinate <c>s = -q - r</c>.
    /// </summary>
    public static class HexCoordinates
    {
        /// <summary>The six neighbour offsets, counter-clockwise starting from +q.</summary>
        public static readonly GridCoord[] Directions =
        {
            new GridCoord(1, 0),
            new GridCoord(1, -1),
            new GridCoord(0, -1),
            new GridCoord(-1, 0),
            new GridCoord(-1, 1),
            new GridCoord(0, 1)
        };

        public static int Distance(GridCoord a, GridCoord b)
        {
            var dq = a.X - b.X;
            var dr = a.Y - b.Y;
            return (Math.Abs(dq) + Math.Abs(dr) + Math.Abs(dq + dr)) / 2;
        }

        /// <summary>Rounds fractional axial coordinates to the hex that contains them.</summary>
        public static GridCoord Round(float q, float r)
        {
            var s = -q - r;
            var rq = Mathf.Round(q);
            var rr = Mathf.Round(r);
            var rs = Mathf.Round(s);

            var dq = Mathf.Abs(rq - q);
            var dr = Mathf.Abs(rr - r);
            var ds = Mathf.Abs(rs - s);

            if (dq > dr && dq > ds)
            {
                rq = -rr - rs;
            }
            else if (dr > ds)
            {
                rr = -rq - rs;
            }

            return new GridCoord((int)rq, (int)rr);
        }

        /// <summary>
        /// Converts offset coordinates (column, row) to axial. Flat-top grids use "odd-q" (odd columns shifted
        /// up), pointy-top grids use "odd-r" (odd rows shifted right), so a column x row block is a rectangle.
        /// </summary>
        public static GridCoord OffsetToAxial(int column, int row, HexOrientation orientation)
        {
            return orientation == HexOrientation.FlatTop
                ? new GridCoord(column, row - (column - (column & 1)) / 2)
                : new GridCoord(column - (row - (row & 1)) / 2, row);
        }

        /// <summary>Inverse of <see cref="OffsetToAxial"/>; returns (column, row).</summary>
        public static Vector2Int AxialToOffset(GridCoord axial, HexOrientation orientation)
        {
            return orientation == HexOrientation.FlatTop
                ? new Vector2Int(axial.X, axial.Y + (axial.X - (axial.X & 1)) / 2)
                : new Vector2Int(axial.X + (axial.Y - (axial.Y & 1)) / 2, axial.Y);
        }
    }
}
