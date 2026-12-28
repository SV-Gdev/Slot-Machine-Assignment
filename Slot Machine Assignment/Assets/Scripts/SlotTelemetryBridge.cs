using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SlotGame
{
    // This class sends a copy of what is happening in the game to the web page that hosts it
    // It only reports things and never changes anything so the real game logic stays safe inside Unity
    public static class SlotTelemetryBridge
    {
        // A small snapshot of how the game looks right now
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

        // A single moment worth reporting such as a spin or a win or a loss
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

        // These two functions live in the browser code and only exist in a web build
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void SlotTelemetry_PushEvent(string jsonPayload);

        [DllImport("__Internal")]
        private static extern void SlotTelemetry_SetState(string jsonPayload);
#endif

        // Takes the current game values and packs them into a snapshot
        // Then turns it into text and hands it to the web page
        // Inside the editor or on other platforms this does nothing at all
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

        // Works the same way as above but reports one thing that just happened
        // along with the credits and bet and payout at that moment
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