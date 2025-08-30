using System;

namespace TJNK.Farwander.World
{
    public static class LOS
    {
        public static bool HasLine(int x0, int y0, int x1, int y1, Func<int,int,bool> blocksVision)
        {
            int dx = Math.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;
            int err = dx + dy;

            int x = x0, y = y0;
            while (true)
            {
                if (blocksVision(x, y)) return false;
                if (x == x1 && y == y1) return true;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x += sx; }
                if (e2 <= dx) { err += dx; y += sy; }
            }
        }
    }
}
