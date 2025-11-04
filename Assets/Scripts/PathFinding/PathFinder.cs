using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.PathFinding
{
    public class PathFinder<T>
    {
        private List<T> _nodes;
        public delegate bool ConnectionCheck(T item1, T item2);
        private ConnectionCheck _connectionCheck;
        public PathFinder(List<T> nodes, ConnectionCheck connectionCheck)
        {
            _nodes = nodes;
            _connectionCheck = connectionCheck;
        }
        public List<T> FindPath(T start, T end)
        {
            List<T> path = new List<T>();
            FindPathRecursive(start, end, path);
            return path;
        }
        public bool FindPathRecursive(T current, T end, List<T> path)
        {
            path.Add(current);
            if (current.Equals(end)) return true;
            List<T> items = _nodes;
            foreach (T item in items)
            {
                if (path.Contains(item) == false && _connectionCheck(current, item))
                {
                    if (FindPathRecursive(item, end, path)) return true;
                }

            }
            path.Remove(current);
            return false;

        }

    }
}
