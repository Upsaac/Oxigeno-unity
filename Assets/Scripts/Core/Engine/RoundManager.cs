using Asfixia.Core.Domain;

namespace Asfixia.Core.Engine
{
    public static class RoundManager
    {
        private static readonly int[] RegenTable = { 40, 60, 60, 35, 0 };

        public static int GetRegeneration(int round)
        {
            int i = round - 1;
            return i >= 0 && i < RegenTable.Length ? RegenTable[i] : 0;
        }

        public static void StartNextRound(GameState state)
        {
            state.GlobalOxygen += GetRegeneration(state.Round);
            state.Round++;
            state.Tick = 0;
            foreach (var agent in state.Agents)
                agent.ResetToStart();
        }
    }
}
