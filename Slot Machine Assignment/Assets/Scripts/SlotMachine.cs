using System.Collections;
using UnityEngine;

namespace SlotGame
{
    // This is the brain of the slot machine
    // It takes the bet and picks the results and pays the player and tells everything else what to do
    public class SlotMachine : MonoBehaviour
    {
        [System.Serializable]
        // Describes one symbol including how often it shows up and what it pays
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
        [SerializeField] private ReelWinGlow winGlow;
        [SerializeField] private JackpotSignGlow jackpotGlow;

        [SerializeField] private int credits = 1000;
        [SerializeField] private int freeSpinsRemaining = 0;

        [Header("Concurrent Spin, Sequential Stop Timing")]
        [SerializeField] private float leftSpinDuration = 0.80f;
        [SerializeField] private float middleSpinDuration = 1.35f;
        [SerializeField] private float rightSpinDuration = 1.90f;
        [SerializeField] private float rightNearMissBonusDuration = 0.55f;

        [Header("Outcome Glow Colors")]
        [SerializeField] private Color matchGoldColor = new Color(1f, 0.89f, 0.54f);
        [SerializeField] private Color mismatchRedColor = new Color(1f, 0.23f, 0.19f);

        // The order here has to match the order of the pictures on the reels
        // A higher weight means the symbol lands more often
        private readonly SymbolRule[] rules =
        {
            new SymbolRule { name = "7",      weight = 1, payoutMultiplier = 150, freeSpins = 0 },
            new SymbolRule { name = "Cherry", weight = 4, payoutMultiplier = 5,   freeSpins = 0 },
            new SymbolRule { name = "Bell",   weight = 3, payoutMultiplier = 10,  freeSpins = 0 },
            new SymbolRule { name = "BAR",    weight = 2, payoutMultiplier = 25,  freeSpins = 3 }
        };

        // Other scripts can check this to know if the machine is busy but only this script can change it
        public bool IsSpinning { get; private set; }

        // Gets the machine ready when the scene opens
        private void Start()
        {
            SeedInitialReels();
            SyncCreditsUI();
            winGlow?.StopGlow();
            jackpotGlow?.StopGlow();
            PublishTelemetryState(false, false, "Ready");
        }

        // Puts random symbols on the reels so the player does not start on a blank screen
        private void SeedInitialReels()
        {
            int count = reelLeft != null ? reelLeft.SymbolCount : 0;
            if (count <= 1) return;

            int r1 = Random.Range(0, count);
            int r2 = Random.Range(0, count);
            int r3 = Random.Range(0, count);

            // If all three happen to match we nudge the last one so it never looks like a free win
            if (r1 == r2 && r2 == r3)
            {
                r3 = (r3 + 1) % count;
            }

            reelLeft?.SetInitialSymbol(r1);
            reelMiddle?.SetInitialSymbol(r2);
            reelRight?.SetInitialSymbol(r3);
        }

        // Called when the player picks a bet
        public void StartSpin(int betAmount)
        {
            // Ignore the click if a spin is already going on
            if (IsSpinning) return;

            // If there are no free spins and not enough money we warn the player instead of spinning
            if (freeSpinsRemaining <= 0 && credits < betAmount)
            {
                StartCoroutine(InsufficientCreditsSequence("Not enough credits"));
                return;
            }

            StartCoroutine(SpinSequence(betAmount));
        }

        // Shows the warning and keeps the buttons locked until the voice line has finished
        private IEnumerator InsufficientCreditsSequence(string message)
        {
            IsSpinning = true;
            winGlow?.StopGlow();
            jackpotGlow?.StopGlow();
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

        // Runs one full round from the lever pull to the payout
        private IEnumerator SpinSequence(int betAmount)
        {
            IsSpinning = true;
            winGlow?.StopGlow();
            jackpotGlow?.StopGlow();
            betMenu?.SetInteractable(false);
            PublishTelemetryState(true, true, "Spinning Reels");

            // Free spins are used up first and only then do we take money from the player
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

            // The results are decided right now before the reels even move
            // The animation is only there to reveal them
            int r1 = RollWeightedIndex();
            int r2 = RollWeightedIndex();
            int r3 = RollWeightedIndex();

            // Start all three reels together, each with a longer duration so they stop Left -> Middle -> Right
            float finalRightDuration = rightSpinDuration + (r1 == r2 ? rightNearMissBonusDuration : 0f);

            bool done1 = reelLeft == null;
            bool done2 = reelMiddle == null;
            bool done3 = reelRight == null;

            reelLeft?.SpinTo(r1, leftSpinDuration, () => done1 = true);
            reelMiddle?.SpinTo(r2, middleSpinDuration, () => done2 = true);
            reelRight?.SpinTo(r3, finalRightDuration, () => done3 = true);

            // Wait in order so the outcome flow mirrors Left stops -> Middle stops -> Right stops
            yield return new WaitUntil(() => done1);
            yield return new WaitUntil(() => done2);
            yield return new WaitUntil(() => done3);

            float outcomeDuration = 0f;

            // Three matching symbols is a win so we pay the bet times the symbol value and add any free spins
            if (r1 == r2 && r2 == r3)
            {
                SymbolRule hit = rules[r1];
                int payout = betAmount * hit.payoutMultiplier;
                credits += payout;
                freeSpinsRemaining += hit.freeSpins;
                SyncCreditsUI();

                winGlow?.PlayGlow(matchGoldColor);
                jackpotGlow?.Pulse(matchGoldColor);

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
            // Anything else is a loss: red symbol glow, no jackpot glow, and prompt to try again
            else
            {
                winGlow?.PlayGlow(mismatchRedColor);
                jackpotGlow?.StopGlow();

                outcomeDuration = slotFeedback != null
                    ? slotFeedback.ShowLoseMessage("Try again")
                    : 0f;

                SlotTelemetryBridge.PublishEvent("lose", "Try again", credits, freeSpinsRemaining, betAmount, 0);
                if (outcomeDuration > 0f)
                {
                    PublishTelemetryState(true, true, "Locked for VO (loseClip)");
                }
            }

            // Let the sound finish before the player can bet again
            if (slotFeedback != null && outcomeDuration > 0f)
            {
                yield return slotFeedback.WaitForOutcomeAudio(outcomeDuration);
            }

            IsSpinning = false;
            betMenu?.SetInteractable(true);
            PublishTelemetryState(false, false, "Ready");
        }

        // A shortcut for sending the current game values to the web page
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

        // Updates the credits and free spin count on screen
        private void SyncCreditsUI()
        {
            if (slotFeedback == null) return;

            slotFeedback.SetCredits(credits, freeSpinsRemaining);
        }

        // Picks a symbol like drawing from a bag where common symbols have more tickets
        private int RollWeightedIndex()
        {
            int totalWeight = 0;
            // First count all the tickets in the bag
            for (int i = 0; i < rules.Length; i++)
            {
                totalWeight += Mathf.Max(0, rules[i].weight);
            }

            // Then draw one and walk down the list until we reach the symbol that owns it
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