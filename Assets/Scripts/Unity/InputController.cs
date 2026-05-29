using UnityEngine;
using UnityEngine.InputSystem;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class InputController : MonoBehaviour
    {
        private PlayerAgent _player;
        private GameManager _gameManager;

        public void Initialize(PlayerAgent player, GameManager gameManager)
        {
            _player = player;
            _gameManager = gameManager;
        }

        void Update()
        {
            if (_player == null) return;

            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            int dx = 0, dy = 0;

            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) dy = 1;
            else if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) dy = -1;
            else if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) dx = 1;
            else if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) dx = -1;
            else return;

            int targetX = _player.X + dx;
            int targetY = _player.Y + dy;

            _player.SetIntention(new Intention(IntentionType.Move, targetX, targetY));
            _gameManager.ExecuteTick();
        }
    }
}
