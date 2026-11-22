using System;

namespace UTask
{
    internal static class ContinuationHelper
    {
        internal static Action<object> InvokeContinuation;

        static ContinuationHelper()
        {
            InvokeContinuation = Continuation;
        }

        private static void Continuation(object state)
        {
            ((Action)state).Invoke();
        }
    }
}
