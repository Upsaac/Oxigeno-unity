namespace Asfixia.Core.Domain
{
    public abstract class Agent
    {
        public int Id { get; }
        public int X { get; set; }
        public int Y { get; set; }
        public int OxygenConsumed { get; set; }

        protected Agent(int id, int startX, int startY)
        {
            Id = id;
            X = startX;
            Y = startY;
            OxygenConsumed = 0;
        }

        public abstract Intention DecideIntention(GameState state);
    }
}
