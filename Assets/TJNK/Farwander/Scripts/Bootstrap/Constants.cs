using UnityEngine;

namespace TJNK.Farwander
{
    public static class GameConstants
    {
        public const int MapSize = 1024;
        public const int TilePixels = 100; // sprite size
        public const float PPU = 100f;     // Pixels Per Unit
        public const int DefaultFovRadius = 12;

        // Layers
        public const string LayerGround = "Ground";
        public const string LayerEntities = "Entities";

        // Sorting layers (names must be added in project settings for perfect control, but code will still run)
        public const string SortingGround = "Ground";
        public const string SortingEntities = "Entities";
        public const string SortingUI = "UI";
    }
}
