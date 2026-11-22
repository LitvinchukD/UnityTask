using System;
using System.Threading;

namespace UTask
{
    internal abstract class AsyncPlayerLoopPromise<TSelf> : IAsyncPlayerLoopPromise, IAsyncPlayerLoopItem, ILinkedNode<TSelf>
        where TSelf : AsyncPlayerLoopPromise<TSelf>, new()
    {
        private static LinkedPool<TSelf> _pool;

        private UnityTaskCompletionSourceCore<VoidResult> _core;
        private CancellationToken _cancellationToken;

        public TSelf NextNode { get; set; }

        protected abstract bool OnUpdate();
        protected abstract void OnReset();

        protected static TSelf Rent(CancellationToken cancellationToken)
        {
            if (!_pool.TryPop(out TSelf result))
                result = new TSelf();

            result._cancellationToken = cancellationToken;
            return result;
        }

        protected UnityTask Start(PlayerLoopTiming timing)
        {
            UnityTask task = new UnityTask(this, _core.Version);
            AsyncPlayerLoop.AddPlayerLoopItem(timing, this);
            return task;
        }

        public void GetResult(short token)
        {
            try
            {
                _core.GetResult(token);
            }
            finally
            {
                TryReturnToPool();
            }
        }

        public UnityTaskStatus GetStatus(short token)
        {
            return _core.GetStatus(token);
        }

        public bool MoveNext()
        {
            if (_cancellationToken.IsCancellationRequested)
            {
                _core.TrySetCanceled();
                return false;
            }

            bool isDone;
            try
            {
                isDone = OnUpdate();
            }
            catch (Exception e)
            {
                _core.TrySetException(e);
                isDone = false;
            }

            if (!isDone)
                return true;

            _core.TrySetResult(default(VoidResult));
            return true;
        }

        public void OnCompleted(Action<object> continuation, object state, short token)
        {
            _core.OnCompleted(continuation, state, token);
        }

        private void TryReturnToPool()
        {
            _core.Reset();
            _pool.TryPush((TSelf)this);
        }
    }
}
