using System;
using UnityEngine;

namespace WTFGames.Hephaestus.Grid.Hex
{
    /// <summary>
    /// Regular hexagons in the local XY plane, addressed by axial coordinates (see <see cref="HexCoordinates"/>).
    /// <see cref="VerticalScale"/> squashes the grid along Y, so on a side-view floor the hexes read as lying
    /// on the ground in perspective (0.5 is close to the classic isometric look).
    /// </summary>
    public sealed class HexGridLayout : IGridLayout
    {
        private static readonly float Sqrt3 = Mathf.Sqrt(3f);

        public HexGridLayout(HexOrientation orientation, float cellSize, float verticalScale = 1f, Vector2 origin = default)
        {
            if (cellSize <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(cellSize), "Cell size must be positive.");
            }

            if (verticalScale <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(verticalScale), "Vertical scale must be positive.");
            }

            Orientation = orientation;
            CellSize = cellSize;
            VerticalScale = verticalScale;
            Origin = origin;
        }

        public HexOrientation Orientation { get; }

        /// <summary>Distance from a hex center to its corners (outer radius), before the vertical squash.</summary>
        public float CellSize { get; }

        /// <summary>Y scale applied to the whole grid.</summary>
        public float VerticalScale { get; }

        /// <summary>Local position of the center of axial cell (0, 0).</summary>
        public Vector2 Origin { get; }

        /// <summary>Half the width and height of one (squashed) hex.</summary>
        public Vector2 CellHalfExtents => Orientation == HexOrientation.FlatTop
            ? new Vector2(CellSize, CellSize * Sqrt3 * 0.5f * VerticalScale)
            : new Vector2(CellSize * Sqrt3 * 0.5f, CellSize * VerticalScale);

        public int CornerCount => 6;

        public int DirectionCount => 6;

        /// <summary>Distance between the centers of neighbouring columns (flat-top) or cells in a row (pointy-top).</summary>
        public float HorizontalSpacing => Orientation == HexOrientation.FlatTop ? CellSize * 1.5f : CellSize * Sqrt3;

        /// <summary>Distance between rows, after the vertical squash.</summary>
        public float VerticalSpacing =>
            (Orientation == HexOrientation.FlatTop ? CellSize * Sqrt3 : CellSize * 1.5f) * VerticalScale;

        public Vector2 CellToLocal(GridCoord cell)
        {
            float x;
            float y;
            if (Orientation == HexOrientation.FlatTop)
            {
                x = CellSize * 1.5f * cell.X;
                y = CellSize * Sqrt3 * (cell.Y + cell.X * 0.5f);
            }
            else
            {
                x = CellSize * Sqrt3 * (cell.X + cell.Y * 0.5f);
                y = CellSize * 1.5f * cell.Y;
            }

            return new Vector2(x, y * VerticalScale) + Origin;
        }

        public GridCoord LocalToCell(Vector2 localPosition)
        {
            var x = (localPosition.x - Origin.x) / CellSize;
            var y = (localPosition.y - Origin.y) / VerticalScale / CellSize;

            float q;
            float r;
            if (Orientation == HexOrientation.FlatTop)
            {
                q = 2f / 3f * x;
                r = -1f / 3f * x + Sqrt3 / 3f * y;
            }
            else
            {
                q = Sqrt3 / 3f * x - 1f / 3f * y;
                r = 2f / 3f * y;
            }

            return HexCoordinates.Round(q, r);
        }

        public void GetCorners(Vector2[] corners)
        {
            var startAngle = Orientation == HexOrientation.FlatTop ? 0f : 30f;
            for (var i = 0; i < 6; i++)
            {
                var angle = (startAngle + 60f * i) * Mathf.Deg2Rad;
                corners[i] = new Vector2(CellSize * Mathf.Cos(angle), CellSize * Mathf.Sin(angle) * VerticalScale);
            }
        }

        public GridCoord GetNeighbour(GridCoord cell, int direction) => cell + HexCoordinates.Directions[direction];

        public int Distance(GridCoord a, GridCoord b) => HexCoordinates.Distance(a, b);
    }
}
