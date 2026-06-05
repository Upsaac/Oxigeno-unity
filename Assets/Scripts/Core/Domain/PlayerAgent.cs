namespace Asfixia.Core.Domain
{
    public class PlayerAgent : Agent
    {
        private Intention _pendingIntention = Intention.Wait;

        public PlayerAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override AgentType Type => AgentType.Player;

        public bool TeleportAvailable { get; private set; } = true;

        public void UseTeleport() => TeleportAvailable = false;

        public void SetIntention(Intention intention) => _pendingIntention = intention;

        public override Intention DecideIntention(GameState state)
        {
            var result = _pendingIntention;
            _pendingIntention = Intention.Wait;
            return result;
        }
    }
}
