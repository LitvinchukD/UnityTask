using System;
using System.Runtime.CompilerServices;

namespace UTask
{
    internal sealed class AsyncStateMachineRunnerPromise<TStateMachine> : IAsyncStateMachineRunnerPromise, ILinkedNode<AsyncStateMachineRunnerPromise<TStateMachine>>
        where TStateMachine : IAsyncStateMachine
    {
        private static LinkedPool<AsyncStateMachineRunnerPromise<TStateMachine>> _pool;

        private readonly Action _moveNext;
        private UnityTaskCompletionSourceCore<VoidResult> _core;
        private TStateMachine _stateMachine;

        public AsyncStateMachineRunnerPromise<TStateMachine> NextNode { get; set; }
        public Action MoveNext => _moveNext;
        public short Version => _core.Version;

        internal AsyncStateMachineRunnerPromise()
        {
            _moveNext = Run;
        }

        public static void SetStateMachine(ref TStateMachine stateMachine, ref IAsyncStateMachineRunnerPromise runnerPromiseFieldRef)
        {
            if (!_pool.TryPop(out AsyncStateMachineRunnerPromise<TStateMachine> result))
            {
                result = new AsyncStateMachineRunnerPromise<TStateMachine>();
            }

            runnerPromiseFieldRef = result;
            result._stateMachine = stateMachine;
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

        public void OnCompleted(Action<object> continuation, object state, short token)
        {
            _core.OnCompleted(continuation, state, token);
        }

        public void SetException(Exception exception)
        {
            _core.TrySetException(exception);
        }

        public void SetResult()
        {
            _core.TrySetResult(default(VoidResult));
        }

        private void Run()
        {
            _stateMachine.MoveNext();
        }

        private void TryReturnToPool()
        {
            _core.Reset();
            _stateMachine = default(TStateMachine);
            _pool.TryPush(this);
        }
    }

    internal sealed class AsyncStateMachineRunnerPromise<TStateMachine, TResult> : IAsyncStateMachineRunnerPromise<TResult>, ILinkedNode<AsyncStateMachineRunnerPromise<TStateMachine, TResult>>
        where TStateMachine : IAsyncStateMachine
    {
        private static LinkedPool<AsyncStateMachineRunnerPromise<TStateMachine, TResult>> _pool;

        private readonly Action _moveNext;
        private UnityTaskCompletionSourceCore<TResult> _core;
        private TStateMachine _stateMachine;

        public AsyncStateMachineRunnerPromise<TStateMachine, TResult> NextNode { get; set; }
        public Action MoveNext => _moveNext;
        public short Version => _core.Version;

        internal AsyncStateMachineRunnerPromise()
        {
            _moveNext = Run;
        }

        public static void SetStateMachine(ref TStateMachine stateMachine, ref IAsyncStateMachineRunnerPromise<TResult> runnerPromiseFieldRef)
        {
            if (!_pool.TryPop(out AsyncStateMachineRunnerPromise<TStateMachine, TResult> result))
            {
                result = new AsyncStateMachineRunnerPromise<TStateMachine, TResult>();
            }

            runnerPromiseFieldRef = result;
            result._stateMachine = stateMachine;
        }

        public TResult GetResult(short token)
        {
            try
            {
                return _core.GetResult(token);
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

        public void OnCompleted(Action<object> continuation, object state, short token)
        {
            _core.OnCompleted(continuation, state, token);
        }

        public void SetException(Exception exception)
        {
            _core.TrySetException(exception);
        }

        public void SetResult(TResult result)
        {
            _core.TrySetResult(result);
        }

        void IUnityTaskSource.GetResult(short token)
        {
            GetResult(token);
        }

        private void Run()
        {
            _stateMachine.MoveNext();
        }

        private void TryReturnToPool()
        {
            _core.Reset();
            _stateMachine = default(TStateMachine);
            _pool.TryPush(this);
        }
    }

    internal sealed class AsyncStateMachineVoidRunnerPromise<TStateMachine> : IAsyncStateMachineVoidRunnerPromise, ILinkedNode<AsyncStateMachineVoidRunnerPromise<TStateMachine>>
        where TStateMachine : IAsyncStateMachine
    {
        private static LinkedPool<AsyncStateMachineVoidRunnerPromise<TStateMachine>> _pool;

        private readonly Action _moveNext;
        private TStateMachine _stateMachine;

        public AsyncStateMachineVoidRunnerPromise<TStateMachine> NextNode { get; set; }
        public Action MoveNext => _moveNext;

        internal AsyncStateMachineVoidRunnerPromise()
        {
            _moveNext = Run;
        }

        public static void SetStateMachine(ref TStateMachine stateMachine, ref IAsyncStateMachineVoidRunnerPromise runnerPromiseFieldRef)
        {
            if (!_pool.TryPop(out AsyncStateMachineVoidRunnerPromise<TStateMachine> result))
            {
                result = new AsyncStateMachineVoidRunnerPromise<TStateMachine>();
            }

            runnerPromiseFieldRef = result;
            result._stateMachine = stateMachine;
        }

        public void TryReturnToPool()
        {
            _stateMachine = default(TStateMachine);
            _pool.TryPush(this);
        }

        private void Run()
        {
            _stateMachine.MoveNext();
        }
    }
}
