using System.Collections.Generic;
using Asfixia.Core.Domain;

namespace Asfixia.Core.AI
{
    public static class AStar
    {
        private const int CostAlive = 1;
        private const int CostBurnt = 3;

        private static readonly (int dx, int dy)[] Directions =
        {
            (1, 0), (-1, 0), (0, 1), (0, -1)
        };

        // Devuelve el siguiente paso hacia el destino, o (-1,-1) si ya está ahí o no hay ruta.
        public static (int x, int y) NextStep(GameState state, int fromX, int fromY, int toX, int toY)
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

            var gScore = new Dictionary<(int, int), int>();
            var cameFrom = new Dictionary<(int, int), (int, int)>();

            var start = (fromX, fromY);
            gScore[start] = 0;
            open.Add(new Node(fromX, fromY, 0, Heuristic(fromX, fromY, toX, toY)));

            while (open.Count > 0)
            {
                var current = open.Min;
                open.Remove(current);

                if (current.X == toX && current.Y == toY)
                    return ReconstructFirstStep(cameFrom, (toX, toY), start);

                foreach (var (dx, dy) in Directions)
                {
                    int nx = current.X + dx;
                    int ny = current.Y + dy;

                    if (!state.IsInBounds(nx, ny)) continue;

                    int moveCost = state.Grid[nx, ny].IsAlive ? CostAlive : CostBurnt;
                    int tentativeG = gScore[(current.X, current.Y)] + moveCost;
                    var neighbor = (nx, ny);

                    if (!gScore.TryGetValue(neighbor, out int existingG) || tentativeG < existingG)
                    {
                        gScore[neighbor] = tentativeG;
                        cameFrom[neighbor] = (current.X, current.Y);
                        open.Add(new Node(nx, ny, tentativeG, tentativeG + Heuristic(nx, ny, toX, toY)));
                    }
                }
            }

            return (-1, -1);
        }

        private static (int, int) ReconstructFirstStep(Dictionary<(int, int), (int, int)> cameFrom, (int, int) end, (int, int) start)
        {
            var current = end;
            while (cameFrom.TryGetValue(current, out var prev) && prev != start)
                current = prev;
            return current;
        }

        private static int Heuristic(int x, int y, int tx, int ty)
            => System.Math.Abs(x - tx) + System.Math.Abs(y - ty);

        private class Node
        {
            public int X, Y, G, F;
            public Node(int x, int y, int g, int f) { X = x; Y = y; G = g; F = f; }
        }
    }
}
