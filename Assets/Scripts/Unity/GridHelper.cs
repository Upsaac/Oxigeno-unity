using UnityEngine;

namespace Asfixia.Unity
{
    public static class GridHelper
    {
        public static Vector3 GridToWorld(int x, int y, float cellSize = 1f)
            => new Vector3(x * cellSize, 0f, y * cellSize);
    }
}
