using System;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public class QueenAgent : DroneAgent
    {
        private static readonly (int dx, int dy)[] Vectors =
        {
            (1, 0), (2, 0), (-1, 0), (-2, 0),
            (0, 1), (0, 2), (0, -1), (0, -2),
            (1, 1), (2, 2), (1, -1), (2, -2),
            (-1, 1), (-2, 2), (-1, -1), (-2, -2)
        };

        public QueenAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override AgentType Type => AgentType.Queen;
        protected override (int dx, int dy)[] MovementVectors => Vectors;
        protected override bool RequiresClearPath => true;

        protected override float EvaluateHeuristic(int nx, int ny, int tx, int ty, GameState state)
        {
            float chebyshev = Math.Max(Math.Abs(nx - tx), Math.Abs(ny - ty));
            float centerBonus = Math.Max(Math.Abs(nx - state.CenterX), Math.Abs(ny - state.CenterY)) <= 2
                ? 1f : 0f;
            return chebyshev - 0.5f * centerBonus;
        }
    }
}
