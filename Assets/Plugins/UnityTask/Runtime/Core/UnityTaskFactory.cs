using System.Threading;

namespace UTask
{
    internal static class UnityTaskFactory
    {
        public static UnityTask Delay(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken = default)
        {
            return AsyncDelayPlayerLoopPromise.Create(seconds, ignoreTimeScale, cancellationToken);
        }

        public static UnityTask DelayFrame(int frames, CancellationToken cancellationToken = default)
        {
            return AsyncDelayFramePlayerLoopPromise.Create(frames, cancellationToken);
        }
    }
}
