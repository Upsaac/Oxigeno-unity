using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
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
        private int _wallSeed;
        private int _wallCount;

        void Start()
        {
            _state = new GameState(boardWidth, boardHeight, initialOxygen);
            _tickEngine = new TickEngine();

            _player = new PlayerAgent(0, 0, 0);
            _state.Agents.Add(_player);
            _state.Agents.Add(new KnightAgent(1, boardWidth - 1, boardHeight - 1));
            _state.Agents.Add(new BishopAgent(2, boardWidth - 1, 0));
            _state.Agents.Add(new QueenAgent(3, 0, boardHeight - 1));

            _wallSeed = WallGenerator.GenerateWalls(_state, warn: msg => Debug.LogWarning(msg));
            _wallCount = CountWalls();

            boardRenderer.Initialize(_state);
            agentRenderer.Initialize(_state.Agents, _player.Id);
            inputController.Initialize(_player, this, boardRenderer);
            inputController.SetState(_state);
            cameraController?.Initialize(_player);
            uiController?.Initialize(_player.Id);
            uiController?.Refresh(_state);
            UpdateReachableHighlight();
        }

        public void ExecuteTick()
        {
            if (_gameOver || _roundOver) return;

            var result = _tickEngine.Execute(_state);

            boardRenderer.Refresh();
            agentRenderer.Refresh(_state.Agents);
            uiController?.Refresh(_state);
            UpdateReachableHighlight();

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

        public void UpdateReachableHighlight()
        {
            var reachable = new List<(int, int)>();
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int nx = _player.X + dx[i];
                int ny = _player.Y + dy[i];
                if (!_state.IsInBounds(nx, ny)) continue;
                if (_state.GetCell(nx, ny).IsWall) continue;
                bool occupiedByAgent = false;
                foreach (var a in _state.Agents)
                    if (a.X == nx && a.Y == ny) { occupiedByAgent = true; break; }
                if (!occupiedByAgent)
                    reachable.Add((nx, ny));
            }

            boardRenderer.SetHighlights(reachable, null);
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
            UpdateReachableHighlight();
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

        private int CountWalls()
        {
            int count = 0;
            for (int x = 0; x < _state.Width; x++)
                for (int y = 0; y < _state.Height; y++)
                    if (_state.GetCell(x, y).IsWall) count++;
            return count;
        }

        private void LogPlaytestData(TickResult result)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[ASFIXIA] Ronda:{_state.Round} Tick:{_state.Tick} | O_global:{_state.GlobalOxygen} | Resultado:{result} | Paredes:{_wallCount} Seed:{_wallSeed}");

            var agents = new List<Agent>(_state.Agents);
            agents.Sort((a, b) => b.RoundWins.CompareTo(a.RoundWins));

            foreach (var agent in agents)
            {
                string nombre = GetAgentLogName(agent);
                string waitInfo = agent.Id == _player.Id ? $" | {agent.WaitCount} waits" : "";
                string teleportInfo = (agent is PlayerAgent pa && !pa.TeleportAvailable)
                    ? " | Teleporte: si" : "";
                sb.AppendLine($"  [{agent.Type}] {nombre}: {agent.RoundWins} rondas | {agent.OxygenConsumed} O2{waitInfo}{teleportInfo}");
            }

            Debug.Log(sb.ToString());
        }

        private static string GetAgentLogName(Agent agent)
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
