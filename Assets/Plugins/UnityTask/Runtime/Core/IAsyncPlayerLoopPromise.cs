namespace UTask
{
    internal interface IAsyncPlayerLoopPromise : IUnityTaskSource
    {
    }

    internal interface IAsyncPlayerLoopItem
    {
        bool MoveNext();
    }
}
