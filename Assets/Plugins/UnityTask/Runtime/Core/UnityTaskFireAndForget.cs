using System;

namespace UTask
{
    internal static class UnityTaskFireAndForget
    {
        public static async UnityTaskVoid Run(UnityTask task)
        {
            try { await task; }
            catch (OperationCanceledException c) { }
            catch (Exception e) { UnityEngine.Debug.LogException(e); }
        }

        public static async UnityTaskVoid Run<TResult>(UnityTask<TResult> task)
        {
            try { await task; }
            catch (OperationCanceledException c) { }
            catch (Exception e) { UnityEngine.Debug.LogException(e); }
        }
    }
}
