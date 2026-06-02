using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Core.Engine
{
    public enum TickResult { Continue, RoundWon, RoundLost, CollapseByOxygen }

    public class TickEngine
    {
        private const int OxygenCostAlive = 1;
        private const int OxygenCostBurnt = 3;
        public const int CenterClaimThreshold = 20;

        public TickResult Execute(GameState state)
        {
            state.LastTickEvents.Clear();

            // Fase 1: todos los agentes declaran intención (solo lectura del estado)
            var intentions = new Dictionary<Agent, Intention>();
            foreach (var agent in state.Agents)
                intentions[agent] = agent.DecideIntention(state);

            // Validar que los movimientos sean dentro del tablero; inválidos -> Wait
            foreach (var agent in state.Agents)
            {
                var intent = intentions[agent];
                if (intent.Type == IntentionType.Move && !state.IsInBounds(intent.TargetX, intent.TargetY))
                    intentions[agent] = Intention.Wait;
            }

            // Fase 2: resolución
            var targets = new Dictionary<(int, int), List<Agent>>();
            foreach (var kv in intentions)
            {
                if (kv.Value.Type != IntentionType.Move) continue;
                var key = (kv.Value.TargetX, kv.Value.TargetY);
                if (!targets.ContainsKey(key)) targets[key] = new List<Agent>();
                targets[key].Add(kv.Key);
            }

            var occupiedByStatic = new HashSet<(int, int)>();
            foreach (var agent in state.Agents)
            {
                if (intentions[agent].Type != IntentionType.Move)
                    occupiedByStatic.Add((agent.X, agent.Y));
            }

            // Pasada A — choque de exactamente 2 agentes en celda libre: rebote bidireccional
            var processedInCollision = new HashSet<Agent>();
            foreach (var kv in targets)
            {
                var target = kv.Key;
                var agentsAtTarget = kv.Value;

                if (agentsAtTarget.Count != 2) continue;
                if (occupiedByStatic.Contains(target)) continue;

                var agentA = agentsAtTarget[0];
                var agentB = agentsAtTarget[1];

                ConsumeOxygenCollision(state, agentA, agentB, target.Item1, target.Item2);
                ApplyBounce(state, agentA, intentions[agentA], occupiedByStatic);
                ApplyBounce(state, agentB, intentions[agentB], occupiedByStatic);

                processedInCollision.Add(agentA);
                processedInCollision.Add(agentB);
            }

            // Pasada B — todos los demás con MOVE: regla original
            foreach (var agent in state.Agents)
            {
                if (processedInCollision.Contains(agent)) continue;

                var intention = intentions[agent];
                if (intention.Type != IntentionType.Move) continue;

                var target = (intention.TargetX, intention.TargetY);
                bool conflict = targets[target].Count > 1;
                bool blockedByAgent = occupiedByStatic.Contains(target);

                if (conflict || blockedByAgent)
                {
                    ConsumeOxygen(state, agent, intention.TargetX, intention.TargetY);
                    state.LastTickEvents.Add(new TickEvent(TickEventType.BlockedSelfStay, agent.Id));
                }
                else
                {
                    ConsumeOxygen(state, agent, intention.TargetX, intention.TargetY);
                    agent.X = intention.TargetX;
                    agent.Y = intention.TargetY;
                }
            }

            // Respiración basal: el jugador paga 1 O_global por hacer WAIT (no afecta eficiencia personal)
            foreach (var agent in state.Agents)
            {
                if (intentions[agent].Type != IntentionType.Wait) continue;
                if (!(agent is PlayerAgent)) continue;

                state.GlobalOxygen -= 1;
                agent.WaitCount++;
                state.LastTickEvents.Add(new TickEvent(TickEventType.WaitedThisTick, agent.Id));
            }

            state.Tick++;

            // Fase 3: limpieza y comprobación de fin de ronda
            if (state.GlobalOxygen <= 0)
                return TickResult.CollapseByOxygen;

            if (state.IsCenterOccupied(out _))
            {
                if (state.GlobalOxygen >= CenterClaimThreshold)
                {
                    state.GlobalOxygen -= CenterClaimThreshold;
                    return TickResult.RoundWon;
                }
                return TickResult.RoundLost;
            }

            if (state.GlobalOxygen < CenterClaimThreshold)
                return TickResult.RoundLost;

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

        private void ConsumeOxygenCollision(GameState state, Agent agentA, Agent agentB, int targetX, int targetY)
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
            agentA.OxygenConsumed += cost;
            agentB.OxygenConsumed += cost;
        }

        private void ApplyBounce(GameState state, Agent agent, Intention intention, HashSet<(int, int)> occupiedByStatic)
        {
            int dx = intention.TargetX - agent.X;
            int dy = intention.TargetY - agent.Y;
            int reboundX = agent.X - dx;
            int reboundY = agent.Y - dy;

            bool valid = state.IsInBounds(reboundX, reboundY)
                         && !occupiedByStatic.Contains((reboundX, reboundY));

            if (valid)
            {
                agent.X = reboundX;
                agent.Y = reboundY;
                state.LastTickEvents.Add(new TickEvent(TickEventType.Rebounded, agent.Id, reboundX, reboundY));
            }
            else
            {
                state.LastTickEvents.Add(new TickEvent(TickEventType.BlockedSelfStay, agent.Id));
            }
        }
    }
}
