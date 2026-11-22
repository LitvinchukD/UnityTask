using System.Threading;

namespace UTask
{
    internal sealed class AsyncDelayFramePlayerLoopPromise : AsyncPlayerLoopPromise<AsyncDelayFramePlayerLoopPromise>
    {
        private int _targetFrame;

        public static UnityTask Create(int frames, CancellationToken cancellationToken = default)
        {
            AsyncDelayFramePlayerLoopPromise promise = Rent(cancellationToken);
            promise._targetFrame = UnityEngine.Time.frameCount + UnityEngine.Mathf.Max(1, frames);

            return promise.Start(PlayerLoopTiming.Update);
        }

        protected override void OnReset()
        {
            _targetFrame = 0;
        }

        protected override bool OnUpdate()
        {
            return UnityEngine.Time.frameCount >= _targetFrame;
        }
    }

    internal sealed class AsyncDelayPlayerLoopPromise : AsyncPlayerLoopPromise<AsyncDelayPlayerLoopPromise>
    {
        private float _remaining;
        private bool _unscaled;

        public static UnityTask Create(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken = default)
        {
            AsyncDelayPlayerLoopPromise promise = Rent(cancellationToken);
            promise._remaining = seconds;
            promise._unscaled = ignoreTimeScale;

            return promise.Start(PlayerLoopTiming.Update);
        }

        protected override void OnReset()
        {
            _remaining = 0;
            _unscaled = false;
        }

        protected override bool OnUpdate()
        {
            _remaining -= _unscaled ? UnityEngine.Time.unscaledDeltaTime : UnityEngine.Time.deltaTime;
            return _remaining <= 0f;
        }
    }

    internal sealed class AsyncOperationPlayerLoopPromise : AsyncPlayerLoopPromise<AsyncOperationPlayerLoopPromise>
    {
        private UnityEngine.AsyncOperation _operation;

        public static UnityTask Create(UnityEngine.AsyncOperation operation, CancellationToken cancellationToken = default)
        {
            AsyncOperationPlayerLoopPromise promise = Rent(cancellationToken);
            promise._operation = operation;

            return promise.Start(PlayerLoopTiming.Update);
        }

        protected override void OnReset()
        {
            _operation = null;
        }

        protected override bool OnUpdate()
        {
            return _operation.isDone;
        }
    }
}
