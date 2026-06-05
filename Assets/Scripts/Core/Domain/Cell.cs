namespace Asfixia.Core.Domain
{
    public class Cell
    {
        public int X { get; }
        public int Y { get; }
        public int Oxygen { get; set; }

        public bool IsAlive => Oxygen > 0;
        public bool IsWall { get; set; } = false;

        public Cell(int x, int y, int oxygen = 1)
        {
            X = x;
            Y = y;
            Oxygen = oxygen;
        }
    }
}
