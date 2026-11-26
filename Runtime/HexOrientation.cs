namespace WTFGames.Hephaestus.Grid.Hex
{
    /// <summary>Which way the hexes point.</summary>
    public enum HexOrientation
    {
        /// <summary>Flat edge on top; columns run along X. Suits long horizontal floors.</summary>
        FlatTop = 0,

        /// <summary>Corner on top; rows run along X (the Fallout 1/2 hex grid).</summary>
        PointyTop = 1
    }
}
