using UnityEngine;
using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Unity
{
    public class BoardRenderer : MonoBehaviour
    {
        [Header("Materials")]
        public Material cellAliveMaterial;
        public Material cellBurntMaterial;
        public Material cellCenterMaterial;
        public Material wallMaterial;
        public Material reachableMaterial;
        public Material reachableBurntMaterial;
        public Material teleportMaterial;

        private GameObject[,] _cellObjects;
        private GameState _state;
        private HashSet<(int, int)> _reachable = new();
        private HashSet<(int, int)> _teleportTargets = new();

        public void Initialize(GameState state)
        {
            _state = state;
            _cellObjects = new GameObject[state.Width, state.Height];

            for (int x = 0; x < state.Width; x++)
            {
                for (int y = 0; y < state.Height; y++)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bool isWall = state.GetCell(x, y).IsWall;
                    go.transform.localScale = isWall
                        ? new Vector3(0.9f, 1.5f, 0.9f)
                        : new Vector3(0.9f, 0.1f, 0.9f);
                    go.transform.position = GridHelper.GridToWorld(x, y);
                    go.transform.parent = transform;
                    go.name = isWall ? $"Wall_{x}_{y}" : $"Cell_{x}_{y}";
                    _cellObjects[x, y] = go;
                }
            }

            Refresh();
        }

        public void SetHighlights(List<(int, int)> reachable, List<(int, int)> teleportTargets)
        {
            _reachable.Clear();
            _teleportTargets.Clear();

            if (reachable != null)
                foreach (var c in reachable) _reachable.Add(c);

            if (teleportTargets != null)
                foreach (var c in teleportTargets) _teleportTargets.Add(c);

            Refresh();
        }

        public void Refresh()
        {
            if (_state == null) return;

            for (int x = 0; x < _state.Width; x++)
            {
                for (int y = 0; y < _state.Height; y++)
                {
                    var cell = _state.GetCell(x, y);
                    var renderer = _cellObjects[x, y].GetComponent<Renderer>();

                    if (cell.IsWall)
                    {
                        renderer.material = wallMaterial;
                        continue;
                    }

                    bool isCenter = x == _state.CenterX && y == _state.CenterY;
                    if (isCenter)
                    {
                        renderer.material = cellCenterMaterial;
                        continue;
                    }

                    if (_teleportTargets.Contains((x, y)))
                    {
                        renderer.material = teleportMaterial;
                        continue;
                    }

                    if (_reachable.Contains((x, y)))
                    {
                        renderer.material = cell.IsAlive ? reachableMaterial : reachableBurntMaterial;
                        continue;
                    }

                    renderer.material = cell.IsAlive ? cellAliveMaterial : cellBurntMaterial;
                }
            }
        }
    }
}
