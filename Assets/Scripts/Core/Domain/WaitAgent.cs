namespace Asfixia.Core.Domain
{
    // Agente placeholder que solo espera — usado hasta implementar PawnAI
    public class WaitAgent : Agent
    {
        public WaitAgent(int id, int startX, int startY) : base(id, startX, startY) { }

        public override Intention DecideIntention(GameState state) => Intention.Wait;
    }
}
