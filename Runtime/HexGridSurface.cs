using System.Collections.Generic;
using UnityEngine;

namespace WTFGames.Hephaestus.Grid.Hex
{
    /// <summary>
    /// A rectangular hex grid in this transform's local XY plane. The lower-left corner of the rectangle is at
    /// the transform's origin and it grows towards +X/+Y. Add a <see cref="GridRenderer"/> next to it to draw it.
    /// </summary>
    [AddComponentMenu("Hephaestus/Grid/Hex Grid Surface")]
    public sealed class HexGridSurface : GridSurface
    {
        [SerializeField] private HexOrientation orientation = HexOrientation.FlatTop;

        [Tooltip("Distance from a hex center to its corners, in local units, before the vertical squash.")]
        [SerializeField, Min(0.01f)] private float cellSize = 0.5f;

        [Tooltip("Y scale of the whole grid. Below 1 the hexes look like they lie on a floor seen from the side.")]
        [SerializeField, Range(0.1f, 1f)] private float verticalScale = 0.5f;

        [SerializeField, Min(1)] private int columns = 20;
        [SerializeField, Min(1)] private int rows = 4;

        public HexOrientation Orientation
        {
            get => orientation;
            set => SetField(ref orientation, value);
        }

        public float CellSize
        {
            get => cellSize;
            set => SetField(ref cellSize, Mathf.Max(0.01f, value));
        }

        public float VerticalScale
        {
            get => verticalScale;
            set => SetField(ref verticalScale, Mathf.Clamp(value, 0.1f, 1f));
        }

        public int Columns
        {
            get => columns;
            set => SetField(ref columns, Mathf.Max(1, value));
        }

        public int Rows
        {
            get => rows;
            set => SetField(ref rows, Mathf.Max(1, value));
        }

        /// <summary>
        /// Picks the column and row counts so that whole hexes fill a local-space rectangle of
        /// <paramref name="size"/> that starts at the origin, and rebuilds the map.
        /// </summary>
        public void FitToSize(Vector2 size)
        {
            var layout = new HexGridLayout(orientation, cellSize, verticalScale);
            var extents = layout.CellHalfExtents;

            // Odd columns (flat-top) or odd rows (pointy-top) are shifted by half a step and need the extra room.
            var shiftX = orientation == HexOrientation.PointyTop ? layout.HorizontalSpacing * 0.5f : 0f;
            var shiftY = orientation == HexOrientation.FlatTop ? layout.VerticalSpacing * 0.5f : 0f;

            columns = Mathf.Max(1, Mathf.FloorToInt((size.x - 2f * extents.x - shiftX) / layout.HorizontalSpacing) + 1);
            rows = Mathf.Max(1, Mathf.FloorToInt((size.y - 2f * extents.y - shiftY) / layout.VerticalSpacing) + 1);
            Rebuild();
        }

        protected override IGridLayout CreateLayout()
        {
            var layout = new HexGridLayout(orientation, cellSize, verticalScale);
            return new HexGridLayout(orientation, cellSize, verticalScale, layout.CellHalfExtents);
        }

        protected override IEnumerable<GridCoord> CreateCells(IGridLayout layout) =>
            HexGridShapes.Rectangle(columns, rows, orientation);

        private void SetField<T>(ref T field, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            MarkDirty();
        }
    }
}
