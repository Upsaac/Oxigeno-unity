using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Core.Engine
{
    public enum TickResult { Continue, VictoryByCenter, CollapseByOxygen, CollapseByFailedClaim }

    public class TickEngine
    {
        private const int OxygenCostAlive = 1;
        private const int OxygenCostBurnt = 3;
        public const int CenterClaimThreshold = 20;

        public TickResult Execute(GameState state)
        {
            // Fase 1: todos los agentes declaran intención (solo lectura del estado)
            var intentions = new Dictionary<Agent, Intention>();
            foreach (var agent in state.Agents)
                intentions[agent] = agent.DecideIntention(state);

            // Fase 2: resolución — detectar conflictos
            var targets = new Dictionary<(int, int), List<Agent>>();
            foreach (var kv in intentions)
            {
                if (kv.Value.Type != IntentionType.Move) continue;
                var key = (kv.Value.TargetX, kv.Value.TargetY);
                if (!targets.ContainsKey(key)) targets[key] = new List<Agent>();
                targets[key].Add(kv.Key);
            }

            foreach (var agent in state.Agents)
            {
                var intention = intentions[agent];
                if (intention.Type != IntentionType.Move) continue;

                var target = (intention.TargetX, intention.TargetY);
                bool conflict = targets[target].Count > 1;

                if (conflict)
                {
                    // Interbloqueo: paga costo pero no se mueve
                    ConsumeOxygen(state, agent, agent.X, agent.Y);
                }
                else
                {
                    // Movimiento válido
                    ConsumeOxygen(state, agent, intention.TargetX, intention.TargetY);
                    agent.X = intention.TargetX;
                    agent.Y = intention.TargetY;
                }
            }

            state.Tick++;

            // Fase 3: limpieza y comprobación de victoria
            if (state.GlobalOxygen <= 0)
                return TickResult.CollapseByOxygen;

            if (state.IsCenterOccupied(out _))
            {
                if (state.GlobalOxygen >= CenterClaimThreshold)
                {
                    state.GlobalOxygen -= CenterClaimThreshold;
                    return TickResult.VictoryByCenter;
                }
                else
                {
                    state.GlobalOxygen = 0;
                    return TickResult.CollapseByFailedClaim;
                }
            }

            return TickResult.Continue;
        }

        private void ConsumeOxygen(GameState state, Agent agent, int targetX, int targetY)
        {
            var cell = state.GetCell(targetX, targetY);
            int cost;
            if (cell.IsAlive)
            {
                cost = OxygenCostAlive;
                cell.Oxygen = 0;
            }
            else
            {
                cost = OxygenCostBurnt;
            }
            state.GlobalOxygen -= cost;
            agent.OxygenConsumed += cost;
        }
    }
}
