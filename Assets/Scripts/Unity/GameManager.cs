using UnityEngine;
using Asfixia.Core.Domain;
using Asfixia.Core.Engine;

namespace Asfixia.Unity
{
    public class GameManager : MonoBehaviour
    {
        [Header("References")]
        public BoardRenderer boardRenderer;
        public AgentRenderer agentRenderer;
        public InputController inputController;
        public UIController uiController;

        [Header("Config")]
        public int boardWidth = 10;
        public int boardHeight = 10;
        public int initialOxygen = 100;

        private GameState _state;
        private PlayerAgent _player;
        private TickEngine _tickEngine;
        private bool _gameOver = false;

        void Start()
        {
            _state = new GameState(boardWidth, boardHeight, initialOxygen);
            _tickEngine = new TickEngine();

            // Jugador empieza en esquina inferior izquierda
            _player = new PlayerAgent(0, 0, 0);
            _state.Agents.Add(_player);

            // Dos drones Peón en esquinas opuestas (sin IA por ahora, solo WAIT)
            _state.Agents.Add(new WaitAgent(1, boardWidth - 1, boardHeight - 1));
            _state.Agents.Add(new WaitAgent(2, boardWidth - 1, 0));

            boardRenderer.Initialize(_state);
            agentRenderer.Initialize(_state.Agents, _player.Id);
            inputController.Initialize(_player, this);
            uiController?.Refresh(_state);
        }

        public void ExecuteTick()
        {
            if (_gameOver) return;

            var result = _tickEngine.Execute(_state);

            boardRenderer.Refresh();
            agentRenderer.Refresh(_state.Agents);
            uiController?.Refresh(_state);

            if (result != TickResult.Continue)
            {
                _gameOver = true;
                uiController?.ShowEndScreen(result, _state);
            }
        }
    }
}
