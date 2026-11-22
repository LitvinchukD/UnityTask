using System;
using UnityEngine;
using UnityEngine.LowLevel;

namespace UTask
{
    internal static class AsyncPlayerLoop
    {
        public const int TimingCount = 8;

        private static AsyncPlayerLoopRunner[] _runners;
        private static bool _isInitialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (_isInitialized)
                return;

            _runners = new AsyncPlayerLoopRunner[TimingCount];
            for (int i = 0; i < _runners.Length; i++)
                _runners[i] = new AsyncPlayerLoopRunner((PlayerLoopTiming)i);

            PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
            InsertAll(ref root);
            PlayerLoop.SetPlayerLoop(root);
            _isInitialized = true;
        }

        public static void AddPlayerLoopItem(PlayerLoopTiming timing, IAsyncPlayerLoopItem loopItem)
        {
            if (loopItem == null)
                throw new ArgumentException(nameof(loopItem), "Loop item cannot be null.");

            if (!_isInitialized)
                Initialize();

            if (!_isInitialized)
                throw new InvalidOperationException("[UnityTask] Not initialized.");

            _runners[(int)timing].AddPlayerLoopItem(loopItem);
        }

        private static void InsertSystem(ref PlayerLoopSystem parent, PlayerLoopTiming timing)
        {
            PlayerLoopSystem newSystem = new PlayerLoopSystem()
            {
                type = GetTimingType(timing),
                updateDelegate = CreateTickDelegate(timing)
            };

            PlayerLoopSystem[] oldChildren = parent.subSystemList ?? Array.Empty<PlayerLoopSystem>();
            PlayerLoopSystem[] newChildren = new PlayerLoopSystem[oldChildren.Length + 1];

            Array.Copy(oldChildren, 0, newChildren, 0, oldChildren.Length);
            newChildren[oldChildren.Length] = newSystem;
            parent.subSystemList = newChildren;
        }

        private static void InsertAll(ref PlayerLoopSystem root)
        {
            PlayerLoopSystem[] systems = root.subSystemList;
            if (systems == null)
                throw new InvalidOperationException("[UnityTask] PlayerLoop has no subsystems; injection is impossible.");

            for (int i = 0; i < systems.Length; i++)
            {
                Type type = systems[i].type;

                if (type == typeof(UnityEngine.PlayerLoop.Initialization))
                    InsertSystem(ref systems[i], PlayerLoopTiming.Initialization);
                else if (type == typeof(UnityEngine.PlayerLoop.EarlyUpdate))
                    InsertSystem(ref systems[i], PlayerLoopTiming.EarlyUpdate);
                else if (type == typeof(UnityEngine.PlayerLoop.FixedUpdate))
                    InsertSystem(ref systems[i], PlayerLoopTiming.FixedUpdate);
                else if (type == typeof(UnityEngine.PlayerLoop.PreUpdate))
                    InsertSystem(ref systems[i], PlayerLoopTiming.PreUpdate);
                else if (type == typeof(UnityEngine.PlayerLoop.Update))
                    InsertSystem(ref systems[i], PlayerLoopTiming.Update);
                else if (type == typeof(UnityEngine.PlayerLoop.PreLateUpdate))
                    InsertSystem(ref systems[i], PlayerLoopTiming.PreLateUpdate);
                else if (type == typeof(UnityEngine.PlayerLoop.PostLateUpdate))
                {
                    InsertSystem(ref systems[i], PlayerLoopTiming.PostLateUpdate);
                    InsertSystem(ref systems[i], PlayerLoopTiming.EndOfFrame);
                }
            }

            root.subSystemList = systems;
        }

        private static PlayerLoopSystem.UpdateFunction CreateTickDelegate(PlayerLoopTiming timing)
        {
            switch (timing)
            {
                case PlayerLoopTiming.Initialization:
                    return TickInitialization;

                case PlayerLoopTiming.EarlyUpdate:
                    return TickEarlyUpdate;

                case PlayerLoopTiming.FixedUpdate:
                    return TickFixedUpdate;

                case PlayerLoopTiming.Update:
                    return TickUpdate;

                case PlayerLoopTiming.PreUpdate:
                    return TickPreUpdate;

                case PlayerLoopTiming.PreLateUpdate:
                    return TickPreLateUpdate;

                case PlayerLoopTiming.PostLateUpdate:
                    return TickPostLateUpdate;

                case PlayerLoopTiming.EndOfFrame:
                    return TickEndOfFrame;

                default:
                    throw new InvalidOperationException("[Timing] is not declared type");
            }
        }

        private static Type GetTimingType(PlayerLoopTiming timing)
        {
            switch (timing)
            {
                case PlayerLoopTiming.Initialization:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskInitialization);

                case PlayerLoopTiming.EarlyUpdate:
                    return typeof (AsyncPlayerLoopHelper.UnityTaskEarlyUpdate);

                case PlayerLoopTiming.PreUpdate:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskPreUpdate);

                case PlayerLoopTiming.FixedUpdate:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskFixedUpdate);

                case PlayerLoopTiming.Update:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskUpdate);

                case PlayerLoopTiming.PostLateUpdate:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskPostLateUpdate);

                case PlayerLoopTiming.PreLateUpdate:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskPreLateUpdate);

                case PlayerLoopTiming.EndOfFrame:
                    return typeof(AsyncPlayerLoopHelper.UnityTaskEndOfFrame);

                default:
                    throw new InvalidOperationException("[Timing] is not declared type");
            }
        }

        private static void TickInitialization()
        {
            RunTiming(PlayerLoopTiming.Initialization);
        }

        private static void TickEarlyUpdate()
        {
            RunTiming(PlayerLoopTiming.EarlyUpdate);
        }

        private static void TickPreUpdate()
        {
            RunTiming(PlayerLoopTiming.PreUpdate);
        }

        private static void TickFixedUpdate()
        {
            RunTiming(PlayerLoopTiming.FixedUpdate);
        }

        private static void TickUpdate()
        {
            RunTiming(PlayerLoopTiming.Update);
        }

        private static void TickPreLateUpdate()
        {
            RunTiming(PlayerLoopTiming.PreLateUpdate);
        }

        private static void TickPostLateUpdate()
        {
            RunTiming(PlayerLoopTiming.PreLateUpdate);
        }

        private static void TickEndOfFrame()
        {
            RunTiming(PlayerLoopTiming.EndOfFrame);
        }

        private static void RunTiming(PlayerLoopTiming loopTiming)
        {
            _runners[(int)loopTiming].Run();
        }
    }
}
