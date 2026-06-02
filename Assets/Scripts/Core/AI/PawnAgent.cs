using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public class PawnAgent : Agent
    {
        public PawnAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override Intention DecideIntention(GameState state)
        {
            var (nx, ny) = AStar.NextStep(state, X, Y, state.CenterX, state.CenterY);

            if (nx == -1)
                return Intention.Wait;

            return new Intention(IntentionType.Move, nx, ny);
        }
    }
}
