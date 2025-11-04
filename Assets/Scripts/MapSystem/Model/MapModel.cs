using System.Collections.Generic;
using System;
using System.Linq;

namespace MapSystem.Model
{
	public class MapModel
	{
		public int Size { get; private set; }
		public IEnumerable<ICoordinate> AllPositions => _tiles.Keys;
		public IEnumerable<CellModel> AllCells => _tiles.Values;

		private Dictionary<ICoordinate, CellModel> _tiles;
		public MapModel(int size, Dictionary<ICoordinate, CellType> customTiles, IEnumerable<ICoordinate> allCoordinates)
		{
			Size = size;

			_tiles = new Dictionary<ICoordinate, CellModel>(allCoordinates.Count());

			foreach (var pos in allCoordinates)
			{
				CellType t = customTiles.ContainsKey(pos) ? customTiles[pos] : CellType.Grass;

				CellModel model;

				model = new CellModel(pos, t);
				_tiles.Add(pos, model);
			}

		}

		public CellModel GetTile(ICoordinate pos)
		{
			return _tiles.GetValueOrDefault(pos);
		}

		public CellModel FindTileOfType(CellType type)
		{
			return _tiles.Values.FirstOrDefault(t => t.CellType == type);
		}
		public IEnumerable<CellModel> FindTilesOfType(CellType type)
		{
			return _tiles.Values.Where(t => t.CellType == type);
		}
        public IEnumerable<ICoordinate> GetRoadCoordinates()
        {
            return _tiles.Where(tile =>
                tile.Value.CellType == CellType.Spawn||
        
                tile.Value.CellType == CellType.Road||
        
                tile.Value.CellType == CellType.Goal
                ).Select(e => e.Key).ToList();
        }
    }

}