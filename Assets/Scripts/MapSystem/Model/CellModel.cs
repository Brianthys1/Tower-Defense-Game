using System;


namespace MapSystem.Model
{
    public class CellModel
    {
        public ICoordinate Position { get; private set; }
        public CellType CellType { get; set; }
        public bool IsTowerPlaced { get; set; }
        public bool IsBlockPlaced { get; set; }

        public CellModel( ICoordinate pos, CellType type)
        {
            Position = pos;
            CellType = type;
        }
    }
}
