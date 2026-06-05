using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class InputController : MonoBehaviour
    {
        private PlayerAgent _player;
        private GameManager _gameManager;
        private BoardRenderer _boardRenderer;
        private Asfixia.Core.Domain.GameState _state;

        private enum InputMode { Normal, TeleportSelecting }
        private InputMode _mode = InputMode.Normal;

        private List<(int, int)> _teleportTargets = new();
        private int _cursorX, _cursorY;

        public void Initialize(PlayerAgent player, GameManager gameManager, BoardRenderer boardRenderer)
        {
            _player = player;
            _gameManager = gameManager;
            _boardRenderer = boardRenderer;
        }

        public void SetState(Asfixia.Core.Domain.GameState state) => _state = state;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.rKey.wasPressedThisFrame)
            {
                _gameManager.RestartGame();
                return;
            }

            if (_player == null) return;

            if (_mode == InputMode.Normal)
                HandleNormalMode(keyboard);
            else
                HandleTeleportMode(keyboard);
        }

        private void HandleNormalMode(Keyboard keyboard)
        {
            if (keyboard.tKey.wasPressedThisFrame && _player.TeleportAvailable)
            {
                EnterTeleportMode();
                return;
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                _player.SetIntention(Intention.Wait);
                _gameManager.ExecuteTick();
                return;
            }

            int dx = 0, dy = 0;
            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) dy = 1;
            else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) dy = -1;
            else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) dx = 1;
            else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) dx = -1;
            else return;

            _player.SetIntention(new Intention(IntentionType.Move, _player.X + dx, _player.Y + dy));
            _gameManager.ExecuteTick();
        }

        private void HandleTeleportMode(Keyboard keyboard)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                ExitTeleportMode();
                return;
            }

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                _player.SetIntention(new Intention(IntentionType.Teleport, _cursorX, _cursorY));
                ExitTeleportMode();
                _gameManager.ExecuteTick();
                return;
            }

            int dx = 0, dy = 0;
            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) dy = 1;
            else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) dy = -1;
            else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) dx = 1;
            else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) dx = -1;
            else return;

            MoveCursorToNext(dx, dy);
        }

        private void EnterTeleportMode()
        {
            _teleportTargets = ComputeTeleportTargets();
            if (_teleportTargets.Count == 0) return;

            _mode = InputMode.TeleportSelecting;
            _cursorX = _teleportTargets[0].Item1;
            _cursorY = _teleportTargets[0].Item2;
            _boardRenderer.SetHighlights(null, _teleportTargets);
        }

        private void ExitTeleportMode()
        {
            _mode = InputMode.Normal;
            _teleportTargets.Clear();
            _gameManager.UpdateReachableHighlight();
        }

        private void MoveCursorToNext(int dx, int dy)
        {
            if (_teleportTargets.Count == 0) return;
            int currentIdx = _teleportTargets.IndexOf((_cursorX, _cursorY));

            // Buscar el candidato más cercano en la dirección dada
            float bestScore = float.MaxValue;
            int bestIdx = currentIdx;

            for (int i = 0; i < _teleportTargets.Count; i++)
            {
                if (i == currentIdx) continue;
                var (tx, ty) = _teleportTargets[i];
                int relX = tx - _cursorX;
                int relY = ty - _cursorY;

                // Debe estar en la dirección general del input
                if (dx != 0 && System.Math.Sign(relX) != System.Math.Sign(dx)) continue;
                if (dy != 0 && System.Math.Sign(relY) != System.Math.Sign(dy)) continue;
                if (dx == 0 && relX != 0) continue;
                if (dy == 0 && relY != 0) continue;

                float dist = relX * relX + relY * relY;
                if (dist < bestScore) { bestScore = dist; bestIdx = i; }
            }

            if (bestIdx != currentIdx)
            {
                (_cursorX, _cursorY) = _teleportTargets[bestIdx];
                _boardRenderer.SetHighlights(null, _teleportTargets);
            }
        }

        private List<(int, int)> ComputeTeleportTargets()
        {
            var result = new List<(int, int)>();
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    if (System.Math.Max(System.Math.Abs(dx), System.Math.Abs(dy)) > 2) continue;

                    int nx = _player.X + dx;
                    int ny = _player.Y + dy;

                    if (_state != null)
                    {
                        if (!_state.IsInBounds(nx, ny)) continue;
                        if (_state.GetCell(nx, ny).IsWall) continue;
                        bool occupied = false;
                        foreach (var a in _state.Agents)
                            if (a.X == nx && a.Y == ny) { occupied = true; break; }
                        if (occupied) continue;
                    }

                    result.Add((nx, ny));
                }
            }
            return result;
        }
    }
}
