namespace Asfixia.Core.Domain
{
    public class Intention
    {
        public IntentionType Type { get; }
        public int TargetX { get; }
        public int TargetY { get; }

        public static readonly Intention Wait = new Intention(IntentionType.Wait, -1, -1);

        public Intention(IntentionType type, int targetX, int targetY)
        {
            Type = type;
            TargetX = targetX;
            TargetY = targetY;
        }
    }
}
