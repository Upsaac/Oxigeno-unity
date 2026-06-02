using UnityEngine;
using UnityEngine.InputSystem;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class CameraController : MonoBehaviour
    {
        [Header("Follow")]
        public float smoothTime = 0.15f;

        [Header("Zoom")]
        public float zoomSpeed = 0.5f;
        public float minZoom = 4f;
        public float maxZoom = 12f;

        private PlayerAgent _player;
        private Vector3 _offset;
        private Vector3 _velocity;
        private Camera _cam;

        public void Initialize(PlayerAgent player)
        {
            _player = player;
            _cam = GetComponent<Camera>() ?? Camera.main;
            _offset = transform.position - GridHelper.GridToWorld(player.X, player.Y);
        }

        void LateUpdate()
        {
            if (_player == null) return;

            // Follow
            Vector3 target = GridHelper.GridToWorld(_player.X, _player.Y) + _offset;
            transform.position = Vector3.SmoothDamp(transform.position, target, ref _velocity, smoothTime);

            // Zoom
            if (Mouse.current != null)
            {
                float scroll = Mouse.current.scroll.ReadValue().y;
                if (scroll != 0f)
                    _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * zoomSpeed, minZoom, maxZoom);
            }
        }
    }
}
