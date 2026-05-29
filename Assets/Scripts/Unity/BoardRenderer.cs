using UnityEngine;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class BoardRenderer : MonoBehaviour
    {
        [Header("Materials")]
        public Material cellAliveMaterial;
        public Material cellBurntMaterial;
        public Material cellCenterMaterial;

        private GameObject[,] _cellObjects;
        private GameState _state;

        public void Initialize(GameState state)
        {
            _state = state;
            _cellObjects = new GameObject[state.Width, state.Height];

            for (int x = 0; x < state.Width; x++)
            {
                for (int y = 0; y < state.Height; y++)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.transform.localScale = new Vector3(0.9f, 0.1f, 0.9f);
                    go.transform.position = GridHelper.GridToWorld(x, y);
                    go.transform.parent = transform;
                    go.name = $"Cell_{x}_{y}";
                    _cellObjects[x, y] = go;
                }
            }

            Refresh();
        }

        public void Refresh()
        {
            if (_state == null) return;

            for (int x = 0; x < _state.Width; x++)
            {
                for (int y = 0; y < _state.Height; y++)
                {
                    var renderer = _cellObjects[x, y].GetComponent<Renderer>();
                    bool isCenter = x == _state.CenterX && y == _state.CenterY;

                    if (isCenter)
                        renderer.material = cellCenterMaterial;
                    else if (_state.Grid[x, y].IsAlive)
                        renderer.material = cellAliveMaterial;
                    else
                        renderer.material = cellBurntMaterial;
                }
            }
        }
    }
}
