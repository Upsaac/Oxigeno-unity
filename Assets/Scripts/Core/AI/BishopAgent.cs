using System;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public class BishopAgent : DroneAgent
    {
        private static readonly (int dx, int dy)[] Vectors =
        {
            (1, 1), (1, -1), (-1, 1), (-1, -1),
            (2, 2), (2, -2), (-2, 2), (-2, -2)
        };

        public BishopAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override AgentType Type => AgentType.Bishop;
        protected override (int dx, int dy)[] MovementVectors => Vectors;
        protected override bool RequiresClearPath => true;

        protected override float EvaluateHeuristic(int nx, int ny, int tx, int ty, GameState state)
        {
            float chebyshev = Math.Max(Math.Abs(nx - tx), Math.Abs(ny - ty));
            int aliveCells = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int cx = nx + dx;
                    int cy = ny + dy;
                    if (state.IsInBounds(cx, cy))
                    {
                        var cell = state.GetCell(cx, cy);
                        if (cell.IsAlive && !cell.IsWall) aliveCells++;
                    }
                }
            }
            return chebyshev - 0.3f * aliveCells;
        }
    }
}
