using System.Threading;

namespace UTask
{
    public static class UnityTaskExtensions
    {
        public static UnityTask ToUnityTask(this UnityEngine.AsyncOperation asyncOperation, CancellationToken cancellationToken = default)
        {
            return AsyncOperationPlayerLoopPromise.Create(asyncOperation, cancellationToken);
        }
    }
}
