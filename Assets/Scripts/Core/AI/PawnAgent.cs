using System;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public class PawnAgent : DroneAgent
    {
        private static readonly (int dx, int dy)[] Vectors =
        {
            (1, 0), (-1, 0), (0, 1), (0, -1)
        };

        public PawnAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override AgentType Type => AgentType.Pawn;
        protected override (int dx, int dy)[] MovementVectors => Vectors;
        protected override bool RequiresClearPath => false;

        protected override float EvaluateHeuristic(int nx, int ny, int tx, int ty, GameState state)
            => Math.Abs(nx - tx) + Math.Abs(ny - ty);
    }
}
