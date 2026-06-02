using System.Collections.Generic;

namespace Asfixia.Core.Domain
{
    public class GameState
    {
        public int Width { get; }
        public int Height { get; }
        public Cell[,] Grid { get; }
        public List<Agent> Agents { get; }
        public int GlobalOxygen { get; set; }
        public int Tick { get; set; }
        public int Round { get; set; }
        public List<TickEvent> LastTickEvents { get; } = new List<TickEvent>();

        public int CenterX => Width / 2;
        public int CenterY => Height / 2;

        public GameState(int width, int height, int initialOxygen = 100)
        {
            Width = width;
            Height = height;
            GlobalOxygen = initialOxygen;
            Tick = 0;
            Round = 1;
            Agents = new List<Agent>();

            Grid = new Cell[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    Grid[x, y] = new Cell(x, y, 1);
        }

        public Cell GetCell(int x, int y) => Grid[x, y];

        public bool IsInBounds(int x, int y) =>
            x >= 0 && x < Width && y >= 0 && y < Height;

        public bool IsCenterOccupied(out Agent occupant)
        {
            foreach (var agent in Agents)
            {
                if (agent.X == CenterX && agent.Y == CenterY)
                {
                    occupant = agent;
                    return true;
                }
            }
            occupant = null;
            return false;
        }
    }
}
