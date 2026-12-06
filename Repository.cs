using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Repositories
{
    public class Repository<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T? Find(Predicate<T> condition)
        {
            return _items.Find(condition);
        }

        public bool Remove(Predicate<T> condition)
        {
            int index = _items.FindIndex(condition);

            if (index == -1)
                return false;

            _items.RemoveAt(index);
            return true;
        }

        public List<T> GetAll()
        {
            return _items.ToList();
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
