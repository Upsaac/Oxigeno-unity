using System;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public abstract class DroneAgent : Agent
    {
        protected DroneAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        protected abstract (int dx, int dy)[] MovementVectors { get; }
        protected virtual bool RequiresClearPath => false;
        protected abstract float EvaluateHeuristic(int nx, int ny, int tx, int ty, GameState state);

        public override Intention DecideIntention(GameState state)
        {
            Func<int, int, int, int, GameState, float> h = EvaluateHeuristic;
            var (nx, ny) = AStar.NextStep(state, X, Y, state.CenterX, state.CenterY,
                                          MovementVectors, h, RequiresClearPath);
            return nx == -1 ? Intention.Wait : new Intention(IntentionType.Move, nx, ny);
        }
    }
}
