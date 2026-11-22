using System;
using System.Runtime.ExceptionServices;

namespace UTask
{
    public sealed class UnityTaskFaultedSource<TResult> : IUnityTaskSource<TResult>
    {
        private readonly ExceptionDispatchInfo _exception;

        public UnityTaskFaultedSource(Exception exception)
        {
            _exception = ExceptionDispatchInfo.Capture(exception);
        }

        public TResult GetResult(short token)
        {
            _exception.Throw();
            return default(TResult);
        }

        public UnityTaskStatus GetStatus(short token)
        {
            return UnityTaskStatus.Faulted;
        }

        public void OnCompleted(Action<object> continuation, object state, short token)
        {
            if (continuation == null)
                throw new ArgumentNullException(nameof(continuation), "Continuation cannot be null.");

            continuation.Invoke(state);
        }

        void IUnityTaskSource.GetResult(short token)
        {
            GetResult(token);
        }
    }
}
