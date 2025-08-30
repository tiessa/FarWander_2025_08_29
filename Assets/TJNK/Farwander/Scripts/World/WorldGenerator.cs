using UnityEngine;

namespace TJNK.Farwander.World
{
    public class WorldGenerator
    {
        readonly int size;
        readonly float scale;
        readonly int seed;
        public TileType[,] Tiles { get; private set; }

        public WorldGenerator(int size, float scale, int seed)
        {
            this.size = size;
            this.scale = Mathf.Max(0.0001f, scale);
            this.seed = seed;
            Tiles = new TileType[size, size];
        }

        public void Generate()
        {
            // Two-octave Perlin with thresholds for water/sand/grass/dirt/stone
            float offX = seed * 0.1234f;
            float offY = seed * 0.9876f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + offX) / size * scale;
                    float ny = (y + offY) / size * scale;
                    float h = Mathf.PerlinNoise(nx, ny) * 0.6f + Mathf.PerlinNoise(nx*2f, ny*2f) * 0.4f;
                    // River-ish bias: subtract a sine band to carve channels
                    h -= Mathf.Abs(Mathf.Sin((x + seed) * 0.0025f)) * 0.08f;

                    TileType t;
                    if (h < 0.30f) t = TileType.Water;
                    else if (h < 0.38f) t = TileType.Sand;
                    else if (h < 0.65f) t = TileType.Grass;
                    else if (h < 0.80f) t = TileType.Dirt;
                    else t = TileType.Stone;

                    Tiles[x, y] = t;
                }
            }
        }

        public bool BlocksVision(int x, int y)
        {
            if (x < 0 || y < 0 || x >= size || y >= size) return true;
            var t = Tiles[x, y];
            return t == TileType.Wall; // Water does not block vision by default
        }

        public bool BlocksMovement(int x, int y)
        {
            if (x < 0 || y < 0 || x >= size || y >= size) return true;
            var t = Tiles[x, y];
            return t == TileType.Wall;
        }
    }
}
