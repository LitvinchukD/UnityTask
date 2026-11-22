using System.Runtime.CompilerServices;

namespace UTask
{
    internal static class UnityTaskStatusExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsCompleted(this UnityTaskStatus status)
        {
            return status != UnityTaskStatus.Pending;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsFaulted(this UnityTaskStatus status)
        {
            return status == UnityTaskStatus.Faulted;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsCanceled(this UnityTaskStatus status)
        {
            return status == UnityTaskStatus.Canceled;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsSucceeded(this UnityTaskStatus status)
        {
            return status == UnityTaskStatus.Succeeded;
        }
    }
}
