using System;

namespace UTask
{
    internal sealed class AsyncPlayerLoopRunner
    {
        private readonly PlayerLoopTiming _timing;

        private IAsyncPlayerLoopItem[] _loopItems;
        private int _tail;
        private bool _isRunning;
        private object _runLock;
        private object _arrayLock;

        public PlayerLoopTiming Timing => _timing;

        internal AsyncPlayerLoopRunner(PlayerLoopTiming timing)
        {
            _timing = timing;
            _loopItems = new IAsyncPlayerLoopItem[64];

            _runLock = new object();
            _arrayLock = new object();
        }

        public void Run()
        {
            lock (_runLock)
            {
                _isRunning = true;
            }

            lock (_arrayLock)
            {
                int curentCount = _tail;
                int writed = 0;

                for (int i = 0; i < curentCount; i++)
                {
                    IAsyncPlayerLoopItem item = _loopItems[i];
                    if (item == null)
                        continue;

                    bool isAlive;
                    try
                    {
                        isAlive = item.MoveNext();
                    }
                    catch (Exception e)
                    {
                        isAlive = false;
                        UnityEngine.Debug.LogException(e);
                    }

                    if (isAlive)
                        _loopItems[writed++] = item;
                }

                int added = _tail - curentCount;
                for (int i = 0; i < added; i++)
                    _loopItems[writed++] = _loopItems[curentCount + i];

                for (int i = writed; i < _tail; i++)
                    _loopItems[i] = null; 
            }

            lock (_runLock)
            {
                _isRunning = false;
            }
        }

        public void AddPlayerLoopItem(IAsyncPlayerLoopItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Item cannot be null.");

            lock (_arrayLock)
            {
                if (_loopItems.Length == _tail)
                    Array.Resize<IAsyncPlayerLoopItem>(ref _loopItems, checked(_tail * 2));

                _loopItems[_tail] = item;
                _tail++;
            }
        }

        public void Clear()
        {
            lock (_arrayLock)
            {
                Array.Clear(_loopItems, 0, _loopItems.Length);
                _tail = 0;
            }
        }
    }
}
