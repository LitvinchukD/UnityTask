using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UTask
{
    [AsyncMethodBuilder(typeof(AsyncUnityTaskMethodBuilder))]
    public readonly struct UnityTask
    {
        private readonly IUnityTaskSource _source;
        private readonly short _token;

        public IUnityTaskSource Source => _source;
        public short Token => _token;
        public UnityTaskStatus Status
        {
            get
            {
                if (_source == null)
                    return UnityTaskStatus.Succeeded;

                return _source.GetStatus(_token);
            }
        }

        public UnityTask(IUnityTaskSource source, short token)
        {
            _source = source;
            _token = token;
        }

        public UnityTaskAwaiter GetAwaiter()
        {
            return new UnityTaskAwaiter(this);
        }

        public void FireAndForget()
        {
            if (_source == null)
                return;

            _ = UnityTaskFireAndForget.Run(this);
        }

        public static UnityTask FromException(Exception exception)
        {
            return new UnityTask(new UnityTaskFaultedSource<VoidResult>(exception), 0);
        }

        public static UnityTask DelayFrame(int frames, CancellationToken cancellationToken = default)
        {
            return UnityTaskFactory.DelayFrame(frames, cancellationToken);
        }
    }

    [AsyncMethodBuilder(typeof(AsyncUnityTaskMethodBuilder<>))]
    public readonly struct UnityTask<TResult>
    {
        private readonly IUnityTaskSource<TResult> _source;
        private readonly short _token;
        private readonly TResult _result;

        public IUnityTaskSource<TResult> Source => _source;
        public short Token => _token;
        public TResult Result => _result;
        public UnityTaskStatus Status
        {
            get
            {
                if (_source == null)
                    return UnityTaskStatus.Succeeded;

                return _source.GetStatus(_token);
            }
        }

        public UnityTask(TResult result)
        {
            _result = result;
            _source = null;
            _token = 0;
        }

        public UnityTask(IUnityTaskSource<TResult> source, short token)
        {
            _source = source;
            _token = token;
            _result = default(TResult);
        }

        public UnityTaskAwaiter<TResult> GetAwaiter()
        {
            return new UnityTaskAwaiter<TResult>(this);
        }

        public void FireAndForget()
        {
            if (_source == null)
                return;

            _ = UnityTaskFireAndForget.Run<TResult>(this);
        }

        public static UnityTask<TResult> FromException(Exception exception)
        {
            return new UnityTask<TResult>(new UnityTaskFaultedSource<TResult>(exception), 0);
        }
    }

    [AsyncMethodBuilder(typeof(AsyncUnityTaskVoidMethodBuilder))]
    public readonly struct UnityTaskVoid
    {
        public void FireAndForget() { }
    }
}
