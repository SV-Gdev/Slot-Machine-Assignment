using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    // Controls one reel including its spinning movement and where it finally stops
    public class ReelStrip : MonoBehaviour
    {
        [SerializeField] private RectTransform stripContainer;
        [SerializeField] private List<Image> symbolSlots = new List<Image>();
        [SerializeField] private Sprite[] symbolSprites;
        [SerializeField] private float symbolStep = 64f;
        [SerializeField] private float spinSpeed = 900f;
        [SerializeField] private bool scrollDown = true;

        private Coroutine spinRoutine;

        // The symbol sitting in the middle and the total number of symbols available
        public int CurrentSymbolIndex { get; private set; }
        public int SymbolCount => symbolSprites != null ? symbolSprites.Length : 0;

        // Places the chosen symbol in the middle and fills the neighbours in order without any animation
        public void SetInitialSymbol(int centerSymbolIndex)
        {
            if (symbolSprites == null || symbolSprites.Length == 0 || symbolSlots.Count == 0) return;

            CurrentSymbolIndex = ((centerSymbolIndex % symbolSprites.Length) + symbolSprites.Length) % symbolSprites.Length;
            int center = symbolSlots.Count / 2;

            if (stripContainer != null)
            {
                stripContainer.anchoredPosition = Vector2.zero;
            }

            for (int i = 0; i < symbolSlots.Count; i++)
            {
                Image slot = symbolSlots[i];
                if (slot == null) continue;

                int spriteIdx = (CurrentSymbolIndex + (i - center) + symbolSprites.Length * 4) % symbolSprites.Length;
                slot.sprite = symbolSprites[spriteIdx];
                slot.type = Image.Type.Simple;
                slot.preserveAspect = true;
                slot.color = Color.white;
            }
        }

        // Starts a new spin and cancels the old one if it is still running
        public void SpinTo(int targetSymbolIndex, float duration, Action onComplete = null)
        {
            if (spinRoutine != null)
            {
                StopCoroutine(spinRoutine);
            }

            spinRoutine = StartCoroutine(SpinRoutine(targetSymbolIndex, duration, onComplete));
        }

        // Scrolls the reel for the given time and then lands on the result
        private IEnumerator SpinRoutine(int targetSymbolIndex, float duration, Action onComplete)
        {
            float direction = scrollDown ? -1f : 1f;
            float elapsed = 0f;

            // Keep moving a little every frame until the time runs out
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float deltaY = direction * spinSpeed * Time.deltaTime;
                MoveStrip(deltaY);
                yield return null;
            }

            // Snap back into place and show the chosen symbol in the middle with its neighbours around it
            if (stripContainer != null)
            {
                stripContainer.anchoredPosition = Vector2.zero;
            }

            if (symbolSprites != null && symbolSprites.Length > 0 && symbolSlots.Count > 0)
            {
                CurrentSymbolIndex = Mathf.Clamp(targetSymbolIndex, 0, symbolSprites.Length - 1);
                int center = symbolSlots.Count / 2;

                for (int i = 0; i < symbolSlots.Count; i++)
                {
                    Image slot = symbolSlots[i];
                    if (slot == null) continue;

                    int spriteIdx = (CurrentSymbolIndex + (i - center) + symbolSprites.Length * 4) % symbolSprites.Length;
                    slot.sprite = symbolSprites[spriteIdx];
                    slot.color = Color.white;
                }
            }

            spinRoutine = null;
            // Let the slot machine know this reel has stopped
            onComplete?.Invoke();
        }

        // Slides the reel and jumps it back after each full step
        // This makes a few images look like an endless strip
        private void MoveStrip(float deltaY)
        {
            if (stripContainer == null || symbolSlots.Count == 0) return;

            Vector2 pos = stripContainer.anchoredPosition;
            pos.y += deltaY;

            while (pos.y <= -symbolStep)
            {
                pos.y += symbolStep;
                RotateSprites(shiftDown: true);
            }

            while (pos.y >= symbolStep)
            {
                pos.y -= symbolStep;
                RotateSprites(shiftDown: false);
            }

            stripContainer.anchoredPosition = pos;
        }

        // Passes each picture along to the next slot and drops a random new one into the empty end
        private void RotateSprites(bool shiftDown)
        {
            if (symbolSprites == null || symbolSprites.Length == 0) return;

            if (shiftDown)
            {
                for (int i = symbolSlots.Count - 1; i > 0; i--)
                {
                    symbolSlots[i].sprite = symbolSlots[i - 1].sprite;
                }
                symbolSlots[0].sprite = symbolSprites[UnityEngine.Random.Range(0, symbolSprites.Length)];
            }
            else
            {
                for (int i = 0; i < symbolSlots.Count - 1; i++)
                {
                    symbolSlots[i].sprite = symbolSlots[i + 1].sprite;
                }
                symbolSlots[symbolSlots.Count - 1].sprite = symbolSprites[UnityEngine.Random.Range(0, symbolSprites.Length)];
            }
        }
    }
}