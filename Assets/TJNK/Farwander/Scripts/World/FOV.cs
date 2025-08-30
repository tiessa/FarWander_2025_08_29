using System;
using System.Collections.Generic;

namespace TJNK.Farwander.World
{
    // Simple recursive shadowcasting FOV on a grid; caller provides BlocksVision(x,y)
    public static class FOV
    {
        public static void Compute(int cx, int cy, int radius, int size,
                                   Func<int,int,bool> blocksVision,
                                   HashSet<(int,int)> visibleOut)
        {
            visibleOut.Clear();
            visibleOut.Add((cx, cy));

            for (int oct = 0; oct < 8; oct++)
                CastLight(cx, cy, 1, 1.0, 0.0, radius, 
                    mult[0,oct], mult[1,oct], mult[2,oct], mult[3,oct], size, blocksVision, visibleOut);
        }

        static int[,] mult = new int[4,8] {
            { 1, 1, 0, 0, -1,-1, 0, 0 },
            { 0, 0, 1, 1,  0, 0,-1,-1 },
            { 0, 0, 1, -1, 0, 0, 1, -1 },
            { 1, -1, 0, 0, 1, -1, 0, 0 }
        };

        static void CastLight(int cx, int cy, int row, double start, double end, int radius,
                              int xx, int xy, int yx, int yy, int size,
                              Func<int,int,bool> blocksVision,
                              HashSet<(int,int)> visible)
        {
            if (start < end) return;
            double radiusSq = radius * radius;

            for (int i = row; i <= radius; i++)
            {
                int dx = -i - 1;
                int dy = -i;
                bool blocked = false;
                double newStart = 0.0;

                while (dx <= 0)
                {
                    dx++;
                    int X = cx + dx * xx + dy * xy;
                    int Y = cy + dx * yx + dy * yy;

                    double lSlope = (dx - 0.5) / (dy + 0.5);
                    double rSlope = (dx + 0.5) / (dy - 0.5);

                    if (start < rSlope) continue;
                    else if (end > lSlope) break;
                    else
                    {
                        // within bounds?
                        if ((X >= 0 && Y >= 0 && X < size && Y < size))
                        {
                            double distSq = dx*dx + dy*dy;
                            if (distSq <= radiusSq)
                                visible.Add((X,Y));

                            if (blocked)
                            {
                                if (blocksVision(X,Y))
                                {
                                    newStart = rSlope;
                                    continue;
                                }
                                else
                                {
                                    blocked = false;
                                    start = newStart;
                                }
                            }
                            else
                            {
                                if (blocksVision(X,Y) && i < radius)
                                {
                                    blocked = true;
                                    CastLight(cx, cy, i+1, start, lSlope, radius, xx,xy,yx,yy,size,blocksVision,visible);
                                    newStart = rSlope;
                                }
                            }
                        }
                    }
                }
                if (blocked) break;
            }
        }
    }
}
