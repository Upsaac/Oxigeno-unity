using System;
using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Core.Engine
{
    public static class WallGenerator
    {
        private static readonly (int x, int y)[] ForbiddenCells =
        {
            (5, 5),   // centro
            (0, 0), (10, 10), (10, 0), (0, 10)  // 4 esquinas
        };

        private static readonly (int dx, int dy)[] Orthogonal =
        {
            (1, 0), (-1, 0), (0, 1), (0, -1)
        };

        public static int GenerateWalls(GameState state,
            int minWalls = 8, int maxWalls = 12, int maxAttempts = 50,
            Action<string> warn = null)
        {
            var rng = new Random();
            int seed = rng.Next();
            rng = new Random(seed);

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                if (attempt == 10)
                    warn?.Invoke("WallGenerator: >10 intentos");

                ClearWalls(state);

                int n = rng.Next(minWalls, maxWalls + 1);
                var candidates = BuildCandidates(state);
                Shuffle(candidates, rng);

                int placed = 0;
                foreach (var (cx, cy) in candidates)
                {
                    if (placed >= n) break;
                    state.GetCell(cx, cy).IsWall = true;
                    placed++;
                }

                if (IsValid(state))
                    return seed;

                ClearWalls(state);
            }

            warn?.Invoke("WallGenerator: fallback sin paredes");
            return seed;
        }

        private static List<(int, int)> BuildCandidates(GameState state)
        {
            var forbidden = new HashSet<(int, int)>(ForbiddenCells);
            var list = new List<(int, int)>();
            for (int x = 0; x < state.Width; x++)
                for (int y = 0; y < state.Height; y++)
                    if (!forbidden.Contains((x, y)) && !state.GetCell(x, y).IsWall)
                        list.Add((x, y));
            return list;
        }

        private static void Shuffle<T>(List<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private static bool IsValid(GameState state)
        {
            int cx = state.CenterX;
            int cy = state.CenterY;

            // Al menos 1 celda adyacente al centro libre
            bool anyFreeAdjacentToCenter = false;
            foreach (var (dx, dy) in Orthogonal)
            {
                int nx = cx + dx;
                int ny = cy + dy;
                if (state.IsInBounds(nx, ny) && !state.GetCell(nx, ny).IsWall)
                {
                    anyFreeAdjacentToCenter = true;
                    break;
                }
            }
            if (!anyFreeAdjacentToCenter) return false;

            // BFS desde cada esquina al centro
            (int, int)[] corners = { (0, 0), (10, 10), (10, 0), (0, 10) };
            foreach (var corner in corners)
            {
                if (!BfsConnected(state, corner.Item1, corner.Item2, cx, cy))
                    return false;
            }

            return true;
        }

        private static bool BfsConnected(GameState state, int startX, int startY, int goalX, int goalY)
        {
            var visited = new HashSet<(int, int)>();
            var queue = new Queue<(int, int)>();
            queue.Enqueue((startX, startY));
            visited.Add((startX, startY));

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                if (x == goalX && y == goalY) return true;

                foreach (var (dx, dy) in Orthogonal)
                {
                    int nx = x + dx;
                    int ny = y + dy;
                    if (!state.IsInBounds(nx, ny)) continue;
                    if (state.GetCell(nx, ny).IsWall) continue;
                    if (visited.Contains((nx, ny))) continue;
                    visited.Add((nx, ny));
                    queue.Enqueue((nx, ny));
                }
            }

            return false;
        }

        private static void ClearWalls(GameState state)
        {
            for (int x = 0; x < state.Width; x++)
                for (int y = 0; y < state.Height; y++)
                    state.GetCell(x, y).IsWall = false;
        }
    }
}
