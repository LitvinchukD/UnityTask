using System.Threading;

namespace UTask
{
    internal struct LinkedPool<T> where T : class, ILinkedNode<T>
    {
        private int _gate;
        private int _size;
        private T _root;

        public bool TryPop(out T item)
        {
            if (Interlocked.CompareExchange(ref _gate, 1, 0) == 0)
            {
                if (_root != null)
                {
                    T nextRoot = _root.NextNode;
                    item = _root;
                    item.NextNode = null;
                    _root = nextRoot;
                    _size--;

                    Interlocked.Exchange(ref _gate, 0);
                    return true;
                }

                Interlocked.Exchange(ref _gate, 0);
            }

            item = default(T);
            return false;
        }

        public bool TryPush(T item)
        {
            if (Interlocked.CompareExchange(ref _gate, 1, 0) == 0)
            {
                if (_size < LinkedPoolHelper.MaxPoolSize)
                {
                    item.NextNode = _root;
                    _root = item;
                    _size++;

                    Interlocked.Exchange(ref _gate, 0);
                    return true;
                }

                Interlocked.Exchange(ref _gate, 0);
            }

            return false;
        }

        public void Clear()
        {
            if (Interlocked.CompareExchange(ref _gate, 1, 0) == 0)
            {
                while (_root != null)
                {
                    T node = _root;
                    _root = node.NextNode;
                    node.NextNode = null;
                }

                _size = 0;
                Interlocked.Exchange(ref _gate, 0);
            }
        }
    }
}
