using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace WTFGames.Hephaestus.Grid.Hex.Tests
{
    public sealed class HexGridLayoutTests
    {
        private static readonly HexOrientation[] Orientations = { HexOrientation.FlatTop, HexOrientation.PointyTop };

        [Test]
        public void CellToLocal_LocalToCell_RoundTrip([ValueSource(nameof(Orientations))] HexOrientation orientation)
        {
            var layout = new HexGridLayout(orientation, 0.37f, 0.5f, new Vector2(1.3f, -2f));

            foreach (var cell in HexGridShapes.Hexagon(6))
            {
                Assert.AreEqual(cell, layout.LocalToCell(layout.CellToLocal(cell)));
            }
        }

        [Test]
        public void LocalToCell_PointsInsideCorners_MapToTheCell([ValueSource(nameof(Orientations))] HexOrientation orientation)
        {
            var layout = new HexGridLayout(orientation, 1f, 0.5f);
            var corners = new Vector2[6];
            layout.GetCorners(corners);
            var cell = new GridCoord(3, -2);
            var center = layout.CellToLocal(cell);

            foreach (var corner in corners)
            {
                Assert.AreEqual(cell, layout.LocalToCell(center + corner * 0.9f));
            }
        }

        [Test]
        public void Neighbours_AreAtDistanceOne_AndTouch([ValueSource(nameof(Orientations))] HexOrientation orientation)
        {
            var layout = new HexGridLayout(orientation, 1f, 0.5f);
            var cell = new GridCoord(2, 5);

            for (var direction = 0; direction < layout.DirectionCount; direction++)
            {
                var neighbour = layout.GetNeighbour(cell, direction);
                Assert.AreEqual(1, layout.Distance(cell, neighbour));

                // The midpoint between two neighbour centers lies on their shared edge.
                var midpoint = (layout.CellToLocal(cell) + layout.CellToLocal(neighbour)) * 0.5f;
                var towardsCell = (layout.CellToLocal(cell) - midpoint) * 0.05f;
                Assert.AreEqual(cell, layout.LocalToCell(midpoint + towardsCell));
                Assert.AreEqual(neighbour, layout.LocalToCell(midpoint - towardsCell));
            }
        }

        [Test]
        public void Distance_MatchesCubeDistance()
        {
            Assert.AreEqual(0, HexCoordinates.Distance(new GridCoord(1, 1), new GridCoord(1, 1)));
            Assert.AreEqual(3, HexCoordinates.Distance(new GridCoord(0, 0), new GridCoord(3, -3)));
            Assert.AreEqual(4, HexCoordinates.Distance(new GridCoord(-2, 0), new GridCoord(1, 1)));
        }

        [Test]
        public void Offset_Axial_RoundTrip([ValueSource(nameof(Orientations))] HexOrientation orientation)
        {
            for (var column = -5; column <= 5; column++)
            {
                for (var row = -5; row <= 5; row++)
                {
                    var axial = HexCoordinates.OffsetToAxial(column, row, orientation);
                    Assert.AreEqual(new Vector2Int(column, row), HexCoordinates.AxialToOffset(axial, orientation));
                }
            }
        }

        [Test]
        public void Rectangle_StartsAtOrigin_AndHasAllCells([ValueSource(nameof(Orientations))] HexOrientation orientation)
        {
            var baseLayout = new HexGridLayout(orientation, 0.5f, 0.5f);
            var layout = new HexGridLayout(orientation, 0.5f, 0.5f, baseLayout.CellHalfExtents);
            var map = new GridMap(layout, HexGridShapes.Rectangle(7, 3, orientation));

            Assert.AreEqual(21, map.CellCount);
            Assert.AreEqual(0f, map.LocalBounds.xMin, 1e-4f);
            Assert.AreEqual(0f, map.LocalBounds.yMin, 1e-4f);
        }

        [Test]
        public void Hexagon_HasExpectedCellCount()
        {
            Assert.AreEqual(1, HexGridShapes.Hexagon(0).Count());
            Assert.AreEqual(7, HexGridShapes.Hexagon(1).Count());
            Assert.AreEqual(19, HexGridShapes.Hexagon(2).Count());
        }

        [Test]
        public void Pathfinder_OnHexGrid_FindsStraightLine()
        {
            var layout = new HexGridLayout(HexOrientation.FlatTop, 1f);
            var pathfinder = new GridPathfinder(new GridMap(layout, HexGridShapes.Hexagon(4)));
            var path = new List<GridCoord>();

            Assert.IsTrue(pathfinder.TryFindPath(new GridCoord(-4, 0), new GridCoord(4, 0), path, out var cost));
            Assert.AreEqual(8, cost);
        }
    }
}
