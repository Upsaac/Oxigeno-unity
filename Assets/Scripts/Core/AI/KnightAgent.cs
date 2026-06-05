using System;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public class KnightAgent : DroneAgent
    {
        private static readonly (int dx, int dy)[] Vectors =
        {
            (1, 2), (2, 1), (2, -1), (1, -2),
            (-1, -2), (-2, -1), (-2, 1), (-1, 2)
        };

        public KnightAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override AgentType Type => AgentType.Knight;
        protected override (int dx, int dy)[] MovementVectors => Vectors;
        protected override bool RequiresClearPath => false;

        protected override float EvaluateHeuristic(int nx, int ny, int tx, int ty, GameState state)
        {
            float chebyshev = Math.Max(Math.Abs(nx - tx), Math.Abs(ny - ty));
            int nearbyEnemies = 0;
            foreach (var agent in state.Agents)
            {
                if (agent.Id == Id) continue;
                if (Math.Max(Math.Abs(agent.X - nx), Math.Abs(agent.Y - ny)) <= 2)
                    nearbyEnemies++;
            }
            return chebyshev + 0.5f * nearbyEnemies;
        }
    }
}
