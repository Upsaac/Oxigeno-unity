namespace Asfixia.Core.Domain
{
    public enum TickEventType { BlockedSelfStay, Rebounded, WaitedThisTick }

    public class TickEvent
    {
        public TickEventType Type { get; }
        public int AgentId { get; }
        public int LandedX { get; }
        public int LandedY { get; }

        public TickEvent(TickEventType type, int agentId, int landedX = -1, int landedY = -1)
        {
            Type = type;
            AgentId = agentId;
            LandedX = landedX;
            LandedY = landedY;
        }
    }
}
