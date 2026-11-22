using System;

namespace UTask
{
    public interface IUnityTaskSource
    {
        UnityTaskStatus GetStatus(short token);
        void GetResult(short token);
        void OnCompleted(Action<object> continuation, object state, short token);
    }

    public interface IUnityTaskSource<T> : IUnityTaskSource
    {
        new T GetResult(short token);
    }
}
