using System;
using System.Runtime.CompilerServices;

namespace UTask
{
    public readonly struct UnityTaskAwaiter : ICriticalNotifyCompletion
    {
        private readonly UnityTask _task;

        public bool IsCompleted => _task.Status.IsCompleted();

        public UnityTaskAwaiter(UnityTask task)
        {
            _task = task;
        }

        public void GetResult()
        {
            if (_task.Source == null)
                return;

            _task.Source.GetResult(_task.Token);
        }

        public void OnCompleted(Action continuation)
        {
            if (_task.Source == null)
            {
                continuation.Invoke();
                return;
            }

            _task.Source.OnCompleted(ContinuationHelper.InvokeContinuation, continuation, _task.Token);
        }

        public void UnsafeOnCompleted(Action continuation)
        {
            OnCompleted(continuation);
        }
    }

    public readonly struct UnityTaskAwaiter<TResult> : ICriticalNotifyCompletion
    {
        private readonly UnityTask<TResult> _task;

        public bool IsCompleted => _task.Status.IsCompleted();

        public UnityTaskAwaiter(UnityTask<TResult> task)
        {
            _task = task;
        }

        public TResult GetResult()
        {
            if (_task.Source == null)
                return _task.Result;

            return _task.Source.GetResult(_task.Token);
        }

        public void UnsafeOnCompleted(Action continuation)
        {
            OnCompleted(continuation);
        }

        public void OnCompleted(Action continuation)
        {
            if (_task.Source == null)
            {
                continuation.Invoke();
                return;
            }

            _task.Source.OnCompleted(ContinuationHelper.InvokeContinuation, continuation, _task.Token);
        }
    }
}
