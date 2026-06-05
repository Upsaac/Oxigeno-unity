using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Asfixia.Core.Domain;
using Asfixia.Core.Engine;

namespace Asfixia.Unity
{
    public class UIController : MonoBehaviour
    {
        public TextMeshProUGUI oxygenText;
        public TextMeshProUGUI thresholdText;
        public TextMeshProUGUI tickText;
        public TextMeshProUGUI roundText;
        public TextMeshProUGUI blockText;
        public TextMeshProUGUI teleportText;
        public GameObject endPanel;
        public TextMeshProUGUI endText;

        private string _endTextBase;
        private int _playerAgentId = -1;
        private Coroutine _blockTextCoroutine;

        public void Initialize(int playerAgentId)
        {
            _playerAgentId = playerAgentId;
        }

        void Start()
        {
            if (endPanel != null) endPanel.SetActive(false);
            if (thresholdText != null)
                thresholdText.text = $"Centro necesita: {TickEngine.CenterClaimThreshold} O2";
            if (blockText != null)
                blockText.text = "";
            if (teleportText != null)
                teleportText.text = "";
        }

        public void Refresh(GameState state)
        {
            if (oxygenText != null)
                oxygenText.text = $"O2 Global: {state.GlobalOxygen}";
            if (tickText != null)
                tickText.text = $"Tick: {state.Tick}";
            if (roundText != null)
                roundText.text = $"Ronda: {state.Round}";

            if (teleportText != null)
            {
                foreach (var agent in state.Agents)
                {
                    if (agent is PlayerAgent pa)
                    {
                        teleportText.text = pa.TeleportAvailable
                            ? "Teletransporte: disponible [T]"
                            : "Teletransporte: gastado";
                        break;
                    }
                }
            }

            foreach (var evt in state.LastTickEvents)
            {
                if (evt.AgentId != _playerAgentId) continue;

                if (evt.Type == TickEventType.BlockedSelfStay)
                    ShowBlockNotification("Movimiento bloqueado");
                else if (evt.Type == TickEventType.Rebounded)
                    ShowBlockNotification($"Rebote - empujado a ({evt.LandedX}, {evt.LandedY})");
                else if (evt.Type == TickEventType.WaitedThisTick)
                    ShowBlockNotification("Esperando...", 0.8f);
                break;
            }
        }

        public void ShowRoundWonScreen(Agent winner, GameState state)
        {
            if (endPanel != null) endPanel.SetActive(true);
            if (endText == null) return;

            string ganador = winner == null ? "Desconocido" : GetAgentName(winner);

            int nextRegen = RoundManager.GetRegeneration(state.Round);
            string regenInfo = nextRegen > 0
                ? $"Regeneracion proxima: +{nextRegen} O2"
                : "Sin regeneracion en la proxima ronda";

            _endTextBase = $"RONDA {state.Round} GANADA\n{ganador} reclamo el centro.\n\n" +
                           $"O2 restante: {state.GlobalOxygen}\n{regenInfo}\n\n" +
                           BuildScoreboard(state);
            endText.text = _endTextBase;
        }

        public void ShowRoundLostScreen(GameState state)
        {
            if (endPanel != null) endPanel.SetActive(true);
            if (endText == null) return;

            int nextRegen = RoundManager.GetRegeneration(state.Round);
            string regenInfo = nextRegen > 0
                ? $"Regeneracion proxima: +{nextRegen} O2"
                : "Sin regeneracion - sesion terminando";

            _endTextBase = $"RONDA {state.Round} SIN GANADOR\nO2 insuficiente para reclamar el centro.\n\n" +
                           $"O2 restante: {state.GlobalOxygen}\n{regenInfo}\n\n" +
                           BuildScoreboard(state);
            endText.text = _endTextBase;
        }

        public void ShowSessionEndScreen(TickResult result, GameState state)
        {
            if (endPanel != null) endPanel.SetActive(true);
            if (endText == null) return;

            string titulo = result switch
            {
                TickResult.CollapseByOxygen => "COLAPSO TOTAL\nEl oxigeno se agoto.",
                TickResult.RoundLost => "FIN DE SESION\nPlaneta sin recursos para continuar.",
                _ => "FIN DE SESION"
            };

            _endTextBase = $"{titulo}\n\n{BuildSessionTable(state)}";
            endText.text = _endTextBase;
        }

        public void HideEndPanel()
        {
            if (endPanel != null) endPanel.SetActive(false);
        }

        public void UpdateCountdown(int seconds)
        {
            if (endText != null)
                endText.text = _endTextBase + $"\n\nReiniciando en {seconds}...";
        }

        private void ShowBlockNotification(string message, float duration = 1.5f)
        {
            if (blockText == null) return;
            if (_blockTextCoroutine != null) StopCoroutine(_blockTextCoroutine);
            _blockTextCoroutine = StartCoroutine(ShowBlockTextFor(message, duration));
        }

        private IEnumerator ShowBlockTextFor(string message, float duration)
        {
            blockText.text = message;
            yield return new WaitForSeconds(duration);
            blockText.text = "";
            _blockTextCoroutine = null;
        }

        private string BuildScoreboard(GameState state)
        {
            var agents = new List<Agent>(state.Agents);
            agents.Sort((a, b) => b.RoundWins.CompareTo(a.RoundWins));

            var sb = new System.Text.StringBuilder("Marcador:\n");
            foreach (var agent in agents)
                sb.AppendLine($"  {GetAgentName(agent)}: {agent.RoundWins} rondas");
            return sb.ToString();
        }

        private string BuildSessionTable(GameState state)
        {
            var agents = new List<Agent>(state.Agents);
            agents.Sort((a, b) =>
            {
                int cmp = b.RoundWins.CompareTo(a.RoundWins);
                return cmp != 0 ? cmp : a.OxygenConsumed.CompareTo(b.OxygenConsumed);
            });

            var sb = new System.Text.StringBuilder("Resultado final:\n");
            for (int i = 0; i < agents.Count; i++)
            {
                var agent = agents[i];
                string marca = i == 0 ? " *" : "";
                sb.AppendLine($"  {GetAgentName(agent)}: {agent.RoundWins} rondas | {agent.OxygenConsumed} O2{marca}");
            }
            return sb.ToString();
        }

        private static string GetAgentName(Agent agent)
        {
            return agent.Type switch
            {
                AgentType.Player => "Jugador",
                AgentType.Knight => "Caballo",
                AgentType.Bishop => "Alfil",
                AgentType.Queen  => "Reina",
                _                => $"Peon {agent.Id}"
            };
        }
    }
}
