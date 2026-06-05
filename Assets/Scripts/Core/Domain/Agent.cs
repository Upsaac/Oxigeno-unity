namespace Asfixia.Core.Domain
{
    public abstract class Agent
    {
        public int Id { get; }
        public virtual AgentType Type => AgentType.Pawn;
        public int X { get; set; }
        public int Y { get; set; }
        public int OxygenConsumed { get; set; }
        public int RoundWins { get; set; }
        public int WaitCount { get; set; }
        public int StartX { get; }
        public int StartY { get; }

        protected Agent(int id, int startX, int startY)
        {
            Id = id;
            X = startX;
            Y = startY;
            StartX = startX;
            StartY = startY;
            OxygenConsumed = 0;
            RoundWins = 0;
        }

        public void ResetToStart()
        {
            X = StartX;
            Y = StartY;
        }

        public abstract Intention DecideIntention(GameState state);
    }
}
