

using System.Collections.Generic;

namespace MapSystem.Model
{
	public interface ICoordinate
	{
		public bool IsAdjacentTo(ICoordinate other);

		public List<ICoordinate> GetNeighbours();
    }

}