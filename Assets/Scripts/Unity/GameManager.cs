using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Text;
using Asfixia.Core.Domain;
using Asfixia.Core.Engine;
using Asfixia.Core.AI;

namespace Asfixia.Unity
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public BoardRenderer boardRenderer;
        public AgentRenderer agentRenderer;
        public InputController inputController;
        public UIController uiController;
        public CameraController cameraController;

        [Header("Config")]
        public int boardWidth = 11;
        public int boardHeight = 11;
        public int initialOxygen = 100;
        public int restartDelay = 5;

        private GameState _state;
        private PlayerAgent _player;
        private TickEngine _tickEngine;
        private bool _gameOver = false;
        private bool _roundOver = false;

        void Start()
        {
            _state = new GameState(boardWidth, boardHeight, initialOxygen);
            _tickEngine = new TickEngine();

            _player = new PlayerAgent(0, 0, 0);
            _state.Agents.Add(_player);
            _state.Agents.Add(new PawnAgent(1, boardWidth - 1, boardHeight - 1));
            _state.Agents.Add(new PawnAgent(2, boardWidth - 1, 0));

            boardRenderer.Initialize(_state);
            agentRenderer.Initialize(_state.Agents, _player.Id);
            inputController.Initialize(_player, this);
            cameraController?.Initialize(_player);
            uiController?.Initialize(_player.Id);
            uiController?.Refresh(_state);
        }

        public void ExecuteTick()
        {
            if (_gameOver || _roundOver) return;

            var result = _tickEngine.Execute(_state);

            boardRenderer.Refresh();
            agentRenderer.Refresh(_state.Agents);
            uiController?.Refresh(_state);

            if (result == TickResult.RoundWon)
            {
                _roundOver = true;
                _state.IsCenterOccupied(out Agent winner);
                if (winner != null) winner.RoundWins++;
                LogPlaytestData(result);
                uiController?.ShowRoundWonScreen(winner, _state);
                StartCoroutine(RoundTransition());
            }
            else if (result == TickResult.RoundLost)
            {
                _roundOver = true;
                LogPlaytestData(result);
                int nextRegen = RoundManager.GetRegeneration(_state.Round);
                if (nextRegen == 0)
                {
                    _gameOver = true;
                    uiController?.ShowSessionEndScreen(result, _state);
                    StartCoroutine(RestartCountdown(restartDelay));
                }
                else
                {
                    uiController?.ShowRoundLostScreen(_state);
                    StartCoroutine(RoundTransition());
                }
            }
            else if (result == TickResult.CollapseByOxygen)
            {
                _gameOver = true;
                LogPlaytestData(result);
                uiController?.ShowSessionEndScreen(result, _state);
                StartCoroutine(RestartCountdown(restartDelay));
            }
        }

        public void RestartGame() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        private IEnumerator RoundTransition()
        {
            yield return new WaitForSeconds(3f);
            RoundManager.StartNextRound(_state);
            boardRenderer.Refresh();
            agentRenderer.Refresh(_state.Agents);
            uiController?.HideEndPanel();
            uiController?.Refresh(_state);
            _roundOver = false;
        }

        private IEnumerator RestartCountdown(int seconds)
        {
            for (int i = seconds; i > 0; i--)
            {
                uiController?.UpdateCountdown(i);
                yield return new WaitForSeconds(1f);
            }
            RestartGame();
        }

        private void LogPlaytestData(TickResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[ASFIXIA] Ronda:{_state.Round} Tick:{_state.Tick} | O_global:{_state.GlobalOxygen} | Resultado:{result}");

            var agents = new System.Collections.Generic.List<Agent>(_state.Agents);
            agents.Sort((a, b) => b.RoundWins.CompareTo(a.RoundWins));

            foreach (var agent in agents)
            {
                string nombre = agent.Id == _player.Id ? "Jugador" : $"Peon {agent.Id}";
                string waitInfo = agent.Id == _player.Id ? $" | {agent.WaitCount} waits" : "";
                sb.AppendLine($"  {nombre}: {agent.RoundWins} rondas | {agent.OxygenConsumed} O2{waitInfo}");
            }

            Debug.Log(sb.ToString());
        }
    }
}
