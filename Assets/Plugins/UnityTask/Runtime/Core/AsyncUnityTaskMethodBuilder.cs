using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace UTask
{
    public struct AsyncUnityTaskMethodBuilder
    {
        private IAsyncStateMachineRunnerPromise _runner;
        private Exception _exception;

        public UnityTask Task
        {
            get
            {
                if (_runner != null)
                    return new UnityTask(_runner, _runner.Version);

                if (_exception != null)
                    return UnityTask.FromException(_exception);

                return default(UnityTask);
            }
        }

        public static AsyncUnityTaskMethodBuilder Create()
        {
            return new AsyncUnityTaskMethodBuilder();
        }

        public void SetException(Exception exception)
        {
            if (_runner == null)
            {
                _exception = exception;
                return;
            }

            _runner.SetException(exception);
        }

        public void SetResult()
        {
            if (_runner == null)
                return;

            _runner.SetResult();
        }

        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineRunnerPromise<TStateMachine>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.OnCompleted(_runner.MoveNext);
        }

        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineRunnerPromise<TStateMachine>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.OnCompleted(_runner.MoveNext);
        }

        public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    public struct AsyncUnityTaskMethodBuilder<TResult>
    {
        private IAsyncStateMachineRunnerPromise<TResult> _runner;
        private Exception _exception;
        private TResult _result;

        public UnityTask<TResult> Task
        {
            get
            {
                if (_runner != null)
                    return new UnityTask<TResult>(_runner, _runner.Version);

                if (_exception != null)
                    return UnityTask<TResult>.FromException(_exception);

                return new UnityTask<TResult>(_result);
            }
        }

        public static AsyncUnityTaskMethodBuilder Create()
        {
            return new AsyncUnityTaskMethodBuilder();
        }

        public void SetException(Exception exception)
        {
            if (_runner == null)
            {
                _exception = exception;
                return;
            }

            _runner.SetException(exception);
        }

        public void SetResult(TResult result)
        {
            if (_runner == null)
            {
                _result = result;
                return;
            }

            _runner.SetResult(result);
        }

        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineRunnerPromise<TStateMachine, TResult>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.OnCompleted(_runner.MoveNext);
        }

        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineRunnerPromise<TStateMachine, TResult>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.OnCompleted(_runner.MoveNext);
        }

        public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }

    public struct AsyncUnityTaskVoidMethodBuilder
    {
        private IAsyncStateMachineVoidRunnerPromise _runner;

        public UnityTaskVoid Task => default(UnityTaskVoid);

        public static AsyncUnityTaskVoidMethodBuilder Create()
        {
            return new AsyncUnityTaskVoidMethodBuilder();
        }

        public void SetResult()
        {
            if (_runner == null)
                return;

            _runner.TryReturnToPool();
        }

        public void SetException(Exception exception)
        {
            if (exception is not OperationCanceledException)
                UnityEngine.Debug.LogException(exception);

            if (_runner != null)
                _runner.TryReturnToPool();
        }

        public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineVoidRunnerPromise<TStateMachine>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.OnCompleted(_runner.MoveNext);
        }


        public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
            where TAwaiter : ICriticalNotifyCompletion
            where TStateMachine : IAsyncStateMachine
        {
            if (_runner == null)
                AsyncStateMachineVoidRunnerPromise<TStateMachine>.SetStateMachine(ref stateMachine, ref _runner);

            awaiter.UnsafeOnCompleted(_runner.MoveNext);
        }

        public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
        {
            stateMachine.MoveNext();
        }

        public void SetStateMachine(IAsyncStateMachine stateMachine) { }
    }
}
