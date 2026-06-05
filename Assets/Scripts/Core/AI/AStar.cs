using System;
using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public static class AStar
    {
        private const int CostAlive = 1;
        private const int CostBurnt = 3;

        public static (int x, int y) NextStep(
            GameState state, int fromX, int fromY, int toX, int toY,
            (int dx, int dy)[] movementVectors,
            Func<int, int, int, int, GameState, float> heuristic,
            bool requireClearPath = false)
        {
            if (fromX == toX && fromY == toY) return (-1, -1);

            var open = new SortedSet<Node>(Comparer<Node>.Create((a, b) =>
            {
                int cmp = a.F.CompareTo(b.F);
                if (cmp != 0) return cmp;
                cmp = a.X.CompareTo(b.X);
                if (cmp != 0) return cmp;
                return a.Y.CompareTo(b.Y);
            }));

            var gScore = new Dictionary<(int, int), float>();
            var cameFrom = new Dictionary<(int, int), (int, int)>();

            var start = (fromX, fromY);
            gScore[start] = 0f;
            open.Add(new Node(fromX, fromY, 0f, heuristic(fromX, fromY, toX, toY, state)));

            while (open.Count > 0)
            {
                var current = open.Min;
                open.Remove(current);

                if (current.X == toX && current.Y == toY)
                    return ReconstructFirstStep(cameFrom, (toX, toY), start);

                foreach (var (dx, dy) in movementVectors)
                {
                    int nx = current.X + dx;
                    int ny = current.Y + dy;

                    if (!state.IsInBounds(nx, ny)) continue;

                    var cell = state.GetCell(nx, ny);
                    if (cell.IsWall) continue;

                    if (requireClearPath && !IsPathClear(state, current.X, current.Y, nx, ny)) continue;

                    float moveCost = cell.IsAlive ? CostAlive : CostBurnt;
                    float tentativeG = gScore[(current.X, current.Y)] + moveCost;
                    var neighbor = (nx, ny);

                    if (!gScore.TryGetValue(neighbor, out float existingG) || tentativeG < existingG)
                    {
                        gScore[neighbor] = tentativeG;
                        cameFrom[neighbor] = (current.X, current.Y);
                        float f = tentativeG + heuristic(nx, ny, toX, toY, state);
                        open.Add(new Node(nx, ny, tentativeG, f));
                    }
                }
            }

            return (-1, -1);
        }

        private static bool IsPathClear(GameState state, int fx, int fy, int tx, int ty)
        {
            int adx = Math.Abs(tx - fx);
            int ady = Math.Abs(ty - fy);
            if (adx <= 1 && ady <= 1) return true;

            int stepX = (tx - fx) / Math.Max(adx, ady);
            int stepY = (ty - fy) / Math.Max(adx, ady);
            int midX = fx + stepX;
            int midY = fy + stepY;

            if (!state.IsInBounds(midX, midY)) return false;
            if (state.GetCell(midX, midY).IsWall) return false;

            foreach (var agent in state.Agents)
                if (agent.X == midX && agent.Y == midY) return false;

            return true;
        }

        private static (int, int) ReconstructFirstStep(Dictionary<(int, int), (int, int)> cameFrom, (int, int) end, (int, int) start)
        {
            var current = end;
            while (cameFrom.TryGetValue(current, out var prev) && prev != start)
                current = prev;
            return current;
        }

        private class Node
        {
            public int X, Y;
            public float G, F;
            public Node(int x, int y, float g, float f) { X = x; Y = y; G = g; F = f; }
        }
    }
}
