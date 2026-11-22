using System;

namespace UTask
{
    internal interface IAsyncStateMachineRunnerPromise : IUnityTaskSource
    {
        Action MoveNext { get; }
        short Version { get; }
        void SetResult();
        void SetException(Exception exception);
    }

    internal interface IAsyncStateMachineRunnerPromise<TResult> : IUnityTaskSource<TResult>
    {
        Action MoveNext { get; }
        short Version { get; }
        void SetResult(TResult result);
        void SetException(Exception exception);
    }

    internal interface IAsyncStateMachineVoidRunnerPromise
    {
        Action MoveNext { get; }
        void TryReturnToPool();
    }
}
