using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    public class ReelStrip : MonoBehaviour
    {
        [SerializeField] private RectTransform stripContainer;
        [SerializeField] private List<Image> symbolSlots = new List<Image>();
        [SerializeField] private Sprite[] symbolSprites; // 0: 7, 1: Cherry, 2: Bell, 3: BAR
        [SerializeField] private float symbolStep = 64f;
        [SerializeField] private float spinSpeed = 900f;
        [SerializeField] private bool scrollDown = true;

        private Coroutine spinRoutine;

        public int CurrentSymbolIndex { get; private set; }
        public int SymbolCount => symbolSprites != null ? symbolSprites.Length : 0;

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

        public void SpinTo(int targetSymbolIndex, float duration, Action onComplete = null)
        {
            if (spinRoutine != null)
            {
                StopCoroutine(spinRoutine);
            }

            spinRoutine = StartCoroutine(SpinRoutine(targetSymbolIndex, duration, onComplete));
        }

        private IEnumerator SpinRoutine(int targetSymbolIndex, float duration, Action onComplete)
        {
            float direction = scrollDown ? -1f : 1f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float deltaY = direction * spinSpeed * Time.deltaTime;
                MoveStrip(deltaY);
                yield return null;
            }

            // Snap center slot to target symbol and reset strip offset cleanly.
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
            onComplete?.Invoke();
        }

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