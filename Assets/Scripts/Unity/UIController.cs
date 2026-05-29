using UnityEngine;
using TMPro;
using Asfixia.Core.Domain;
using Asfixia.Core.Engine;

namespace Asfixia.Unity
{
    public class UIController : MonoBehaviour
    {
        public TextMeshProUGUI oxygenText;
        public TextMeshProUGUI thresholdText;
        public TextMeshProUGUI tickText;
        public GameObject endPanel;
        public TextMeshProUGUI endText;

        void Start()
        {
            if (endPanel != null) endPanel.SetActive(false);
            if (thresholdText != null)
                thresholdText.text = $"Umbral: {TickEngine.CenterClaimThreshold}";
        }

        public void Refresh(GameState state)
        {
            if (oxygenText != null)
                oxygenText.text = $"O₂ Global: {state.GlobalOxygen}";
            if (tickText != null)
                tickText.text = $"Tick: {state.Tick}";
        }

        public void ShowEndScreen(TickResult result, GameState state)
        {
            if (endPanel != null) endPanel.SetActive(true);
            if (endText == null) return;

            endText.text = result switch
            {
                TickResult.VictoryByCenter => "VICTORIA\nCentro reclamado con éxito.",
                TickResult.CollapseByFailedClaim => "COLAPSO\nLlegaste al centro pero el oxígeno era insuficiente.",
                TickResult.CollapseByOxygen => $"COLAPSO\nEl oxígeno se agotó.\nEficiencia: {GetEfficiencyWinner(state)}",
                _ => ""
            };
        }

        private string GetEfficiencyWinner(GameState state)
        {
            Agent winner = null;
            int minConsumed = int.MaxValue;
            foreach (var agent in state.Agents)
            {
                if (agent.OxygenConsumed < minConsumed)
                {
                    minConsumed = agent.OxygenConsumed;
                    winner = agent;
                }
            }
            return winner != null ? $"Sobreviviente: Agente {winner.Id} ({minConsumed} O₂ consumido)" : "";
        }
    }
}
