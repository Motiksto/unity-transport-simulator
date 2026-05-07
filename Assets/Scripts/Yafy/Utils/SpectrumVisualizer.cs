using UnityEngine;
using UnityEngine.UI;
using Yafy.Controllers;
using Yafy.Core;

namespace Yafy.Utils
{
    public class SpectrumVisualizer : MonoBehaviour
    {
        [SerializeField] private Transform barParent;
        [SerializeField] private GameObject barPrefab;
        [SerializeField] private int barCount = 20;
        [SerializeField] private float barWidth = 10f;
        [SerializeField] private float barSpacing = 5f;
        [SerializeField] private float heightMultiplier = 100f;
        [SerializeField] private float smoothSpeed = 0.1f;
        [SerializeField] private bool useColorGradient = true;

        private Image[] bars;
        private float[] spectrum = new float[256];
        private float[] barHeights;
        private YafyPlayerController player;

        private void Start()
        {
            player = YafyManager.Instance?.PlayerController;
            if (barParent != null && barPrefab != null)
            {
                InitializeBars();
            }
            else
            {
                YafyManager.Instance?.LogError("SpectrumVisualizer: barParent or barPrefab is not assigned");
            }
        }

        private void InitializeBars()
        {
            bars = new Image[barCount];
            barHeights = new float[barCount];

            for (int i = 0; i < barCount; i++)
            {
                GameObject barObj = Instantiate(barPrefab, barParent);
                barObj.name = $"Bar_{i}";

                bars[i] = barObj.GetComponent<Image>();
                if (bars[i] == null)
                {
                    bars[i] = barObj.AddComponent<Image>();
                }

                if (useColorGradient)
                {
                    bars[i].color = Color.HSVToRGB(i / (float)barCount, 0.8f, 1f);
                }

                RectTransform rect = barObj.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(barWidth, 0f);
                rect.anchorMin = new Vector2(0, 0);
                rect.anchorMax = new Vector2(0, 0);
                rect.pivot = new Vector2(0.5f, 0f);
                rect.anchoredPosition = new Vector2(i * (barWidth + barSpacing), 0);

                barHeights[i] = 0f;
            }

            YafyManager.Instance?.Log($"Spectrum visualizer initialized with {barCount} bars");
        }

        private void Update()
        {
            if (player == null || bars == null || !player.IsPlaying)
            {
                return;
            }

            player.GetSpectrumData(ref spectrum);

            for (int i = 0; i < barCount; i++)
            {
                int spectrumIndex = i * spectrum.Length / barCount;
                float targetHeight = spectrum[spectrumIndex] * heightMultiplier;

                barHeights[i] = Mathf.Lerp(barHeights[i], targetHeight, smoothSpeed);

                RectTransform rect = bars[i].GetComponent<RectTransform>();
                Vector2 size = rect.sizeDelta;
                size.y = barHeights[i];
                rect.sizeDelta = size;
            }
        }

        public void SetActive(bool active)
        {
            if (barParent != null)
            {
                barParent.gameObject.SetActive(active);
            }
        }
    }
}