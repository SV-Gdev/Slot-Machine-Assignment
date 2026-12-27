using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SlotGame
{
    /// <summary>
    /// Read-only WebGL telemetry bridge that forwards UI/state snapshots to the hosting browser page.
    /// Zero gameplay coupling: all RNG, credits, and audio gating remain strictly in C#.
    /// </summary>
    public static class SlotTelemetryBridge
    {
        [Serializable]
        private struct TelemetryState
        {
            public string scene;
            public int credits;
            public int freeSpins;
            public bool isSpinning;
            public bool betMenuLocked;
            public string lockReason;
        }

        [Serializable]
        private struct TelemetryEvent
        {
            public string kind;
            public string message;
            public int credits;
            public int freeSpins;
            public int betAmount;
            public int payout;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void SlotTelemetry_PushEvent(string jsonPayload);

        [DllImport("__Internal")]
        private static extern void SlotTelemetry_SetState(string jsonPayload);
#endif

        public static void PublishState(
            string scene,
            int credits,
            int freeSpins,
            bool isSpinning,
            bool betMenuLocked,
            string lockReason)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var state = new TelemetryState
            {
                scene = scene,
                credits = credits,
                freeSpins = freeSpins,
                isSpinning = isSpinning,
                betMenuLocked = betMenuLocked,
                lockReason = lockReason
            };
            SlotTelemetry_SetState(JsonUtility.ToJson(state));
#endif
        }

        public static void PublishEvent(
            string kind,
            string message,
            int credits,
            int freeSpins,
            int betAmount,
            int payout)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var evt = new TelemetryEvent
            {
                kind = kind,
                message = message,
                credits = credits,
                freeSpins = freeSpins,
                betAmount = betAmount,
                payout = payout
            };
            SlotTelemetry_PushEvent(JsonUtility.ToJson(evt));
#endif
        }
    }
}
