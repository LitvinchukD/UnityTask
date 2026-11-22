using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace UTask
{
    public struct UnityTaskCompletionSourceCore<TResult>
    {
        private static readonly Action<object> _sentinel = CompletionSentinel;

        private int _completedCount;
        private UnityTaskStatus _status;
        private TResult _result;
        private ExceptionDispatchInfo _exception;
        private Action<object> _continuation;
        private object _continuationState;
        private short _version;

        public short Version => _version;

        public bool TrySetResult(TResult result)
        {
            if (Interlocked.Increment(ref _completedCount) == 1)
            {
                _status = UnityTaskStatus.Succeeded;
                _result = result;

                InvokeContinuation();
                return true;
            }

            return false;
        }

        public bool TrySetException(Exception exception)
        {
            if (_exception == null)
                throw new ArgumentNullException(nameof(exception), "Exception cannot be null.");

            if (Interlocked.Increment(ref _completedCount) == 1)
            {
                if (exception is OperationCanceledException)
                    _status = UnityTaskStatus.Canceled;
                else
                    _status = UnityTaskStatus.Faulted;

                _exception = ExceptionDispatchInfo.Capture(exception);

                InvokeContinuation();
                return true;
            }

            return false;
        }

        public bool TrySetCanceled(CancellationToken cancellationToken = default)
        {
            if (Interlocked.Increment(ref _completedCount) == 1)
            {
                _status = UnityTaskStatus.Canceled;
                _exception = ExceptionDispatchInfo.Capture(new OperationCanceledException(cancellationToken));

                InvokeContinuation();
                return true;
            }

            return false;
        }

        public readonly UnityTaskStatus GetStatus(short token)
        {
            ValidateToken(token);
            return _status;
        }

        public readonly TResult GetResult(short token)
        {
            ValidateToken(token);
            if (_status == UnityTaskStatus.Pending)
                throw new InvalidOperationException("[UnityTask] The task is not yet completed. GameTask can only be consumed via 'await'.");

            if (_exception != null)
                _exception.Throw();

            return _result;
        }

        public void OnCompleted(Action<object> continuation, object state, short token)
        {
            if (continuation == null)
                throw new ArgumentNullException(nameof(continuation), "Continuation cannot be null.");

            ValidateToken(token);
            if (_continuationState != null)
                throw new InvalidOperationException("[UnityTask] A continuation is already registered. A GameTask cannot be awaited twice.");

            _continuationState = state;
            Action<object> oldContinuation = Interlocked.CompareExchange(ref _continuation, continuation, null);
            if (oldContinuation != null)
            {
                if (!ReferenceEquals(oldContinuation, _sentinel))
                    throw new InvalidOperationException("[UnityTask] A continuation is already registered. A GameTask cannot be awaited twice.");

                continuation.Invoke(state);
            }

        }

        public void Reset()
        {
            unchecked
            {
                _version--;
            }

            _exception = null;
            _continuation = null;
            _continuationState = null;
            _result = default(TResult);
            _status = UnityTaskStatus.Pending;
            _completedCount = 0;
        }

        private void InvokeContinuation()
        {
            if (_continuation != null || Interlocked.CompareExchange(ref _continuation, _sentinel, null) != null)
                _continuation.Invoke(_continuationState);
        }

        private readonly void ValidateToken(short token)
        {
            if (token != _version)
                throw new InvalidOperationException(
                    "[UnityTask] Token version mismatch (expected " + _version + ", got " + token + "). " +
                    "The task source has been recycled: you are awaiting the same GameTask twice " +
                    "or reading its status after completion.");
        }

        private static void CompletionSentinel(object _)
        {
            throw new InvalidOperationException("[UnityTask] The sentinel delegate should never be invoked.");
        }
    }
}
