using System.Collections;
using UnityEngine;

namespace SlotGame
{
    public class SlotMachine : MonoBehaviour
    {
        [System.Serializable]
        private struct SymbolRule
        {
            public string name;
            public int weight;
            public int payoutMultiplier;
            public int freeSpins;
        }

        [SerializeField] private LeverAnimator leverAnimator;
        [SerializeField] private ReelStrip reelLeft;
        [SerializeField] private ReelStrip reelMiddle;
        [SerializeField] private ReelStrip reelRight;
        [SerializeField] private SlotFeedback slotFeedback;
        [SerializeField] private BetMenu betMenu;

        [SerializeField] private int credits = 1000;
        [SerializeField] private int freeSpinsRemaining = 0;

        // Index order matches ReelStrip symbolSprites: 0: 7, 1: Cherry, 2: Bell, 3: BAR
        private readonly SymbolRule[] rules =
        {
            new SymbolRule { name = "7",      weight = 1, payoutMultiplier = 150, freeSpins = 0 },
            new SymbolRule { name = "Cherry", weight = 4, payoutMultiplier = 5,   freeSpins = 0 },
            new SymbolRule { name = "Bell",   weight = 3, payoutMultiplier = 10,  freeSpins = 0 },
            new SymbolRule { name = "BAR",    weight = 2, payoutMultiplier = 25,  freeSpins = 3 }
        };

        public bool IsSpinning { get; private set; }

        private void Start()
        {
            SeedInitialReels();
            SyncCreditsUI();
            PublishTelemetryState(false, false, "Ready");
        }

        private void SeedInitialReels()
        {
            int count = reelLeft != null ? reelLeft.SymbolCount : 0;
            if (count <= 1) return;

            int r1 = Random.Range(0, count);
            int r2 = Random.Range(0, count);
            int r3 = Random.Range(0, count);

            // Prevent an accidental 3-of-a-kind before the player pulls the lever.
            if (r1 == r2 && r2 == r3)
            {
                r3 = (r3 + 1) % count;
            }

            reelLeft?.SetInitialSymbol(r1);
            reelMiddle?.SetInitialSymbol(r2);
            reelRight?.SetInitialSymbol(r3);
        }

        public void StartSpin(int betAmount)
        {
            if (IsSpinning) return;

            if (freeSpinsRemaining <= 0 && credits < betAmount)
            {
                StartCoroutine(InsufficientCreditsSequence("Not enough credits"));
                return;
            }

            StartCoroutine(SpinSequence(betAmount));
        }

        private IEnumerator InsufficientCreditsSequence(string message)
        {
            IsSpinning = true;
            betMenu?.SetInteractable(false);
            PublishTelemetryState(true, true, "Locked for VO (insufficientCreditsClip)");
            SlotTelemetryBridge.PublishEvent("insufficient", message, credits, freeSpinsRemaining, 0, 0);

            float clipDuration = slotFeedback != null
                ? slotFeedback.ShowInsufficientCreditsMessage(message)
                : 0f;

            if (slotFeedback != null && clipDuration > 0f)
            {
                yield return slotFeedback.WaitForOutcomeAudio(clipDuration);
            }

            IsSpinning = false;
            betMenu?.SetInteractable(true);
            PublishTelemetryState(false, false, "Ready");
        }

        private IEnumerator SpinSequence(int betAmount)
        {
            IsSpinning = true;
            betMenu?.SetInteractable(false);
            PublishTelemetryState(true, true, "Spinning Reels");

            if (freeSpinsRemaining > 0)
            {
                freeSpinsRemaining--;
                SyncCreditsUI();
                slotFeedback?.ShowMessage($"Free Spin! ({freeSpinsRemaining} left)");
                SlotTelemetryBridge.PublishEvent("spin", $"Free Spin! ({freeSpinsRemaining} left)", credits, freeSpinsRemaining, 0, 0);
            }
            else
            {
                credits = Mathf.Max(0, credits - betAmount);
                SyncCreditsUI();
                slotFeedback?.ShowMessage($"Bet {betAmount}G");
                SlotTelemetryBridge.PublishEvent("spin", $"Bet {betAmount}G", credits, freeSpinsRemaining, betAmount, 0);
            }

            leverAnimator?.Pull();

            int r1 = RollWeightedIndex();
            int r2 = RollWeightedIndex();
            int r3 = RollWeightedIndex();

            bool done1 = false, done2 = false, done3 = false;
            reelLeft?.SpinTo(r1, 0.80f, () => done1 = true);
            reelMiddle?.SpinTo(r2, 1.15f, () => done2 = true);
            reelRight?.SpinTo(r3, 1.50f, () => done3 = true);

            yield return new WaitUntil(() => done1 && done2 && done3);

            float outcomeDuration = 0f;

            if (r1 == r2 && r2 == r3)
            {
                SymbolRule hit = rules[r1];
                int payout = betAmount * hit.payoutMultiplier;
                credits += payout;
                freeSpinsRemaining += hit.freeSpins;
                SyncCreditsUI();

                string bonusText = hit.freeSpins > 0 ? $" +{hit.freeSpins}FS" : "";
                string winMessage = $"{hit.name} 3x +{payout}G{bonusText}";
                outcomeDuration = slotFeedback != null
                    ? slotFeedback.ShowWinMessage(winMessage)
                    : 0f;

                SlotTelemetryBridge.PublishEvent("win", winMessage, credits, freeSpinsRemaining, betAmount, payout);
                if (outcomeDuration > 0f)
                {
                    PublishTelemetryState(true, true, "Locked for VO (winClip)");
                }
            }
            else
            {
                outcomeDuration = slotFeedback != null
                    ? slotFeedback.ShowLoseMessage("Try again")
                    : 0f;

                SlotTelemetryBridge.PublishEvent("lose", "Try again", credits, freeSpinsRemaining, betAmount, 0);
                if (outcomeDuration > 0f)
                {
                    PublishTelemetryState(true, true, "Locked for VO (loseClip)");
                }
            }

            if (slotFeedback != null && outcomeDuration > 0f)
            {
                yield return slotFeedback.WaitForOutcomeAudio(outcomeDuration);
            }

            IsSpinning = false;
            betMenu?.SetInteractable(true);
            PublishTelemetryState(false, false, "Ready");
        }

        private void PublishTelemetryState(bool isSpinning, bool betMenuLocked, string lockReason)
        {
            SlotTelemetryBridge.PublishState(
                "SampleScene",
                credits,
                freeSpinsRemaining,
                isSpinning,
                betMenuLocked,
                lockReason);
        }

        private void SyncCreditsUI()
        {
            if (slotFeedback == null) return;

            slotFeedback.SetCredits(credits, freeSpinsRemaining);
        }

        private int RollWeightedIndex()
        {
            int totalWeight = 0;
            for (int i = 0; i < rules.Length; i++)
            {
                totalWeight += Mathf.Max(0, rules[i].weight);
            }

            int roll = Random.Range(0, totalWeight);
            int cumulative = 0;

            for (int i = 0; i < rules.Length; i++)
            {
                cumulative += Mathf.Max(0, rules[i].weight);
                if (roll < cumulative)
                {
                    return i;
                }
            }

            return 0;
        }
    }
}