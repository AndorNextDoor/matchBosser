using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComboManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private string comboPrefix = "combo x";
    [SerializeField] private MatchesRemover matchesRemover;
    [SerializeField] private Slider comboSlider;

    [SerializeField] private float comboTimer;
    private float currentTimer;
    private float currentCombo;

    private void Awake()
    {
        matchesRemover.OnGemRemoved += OnGemRemoved;
        comboSlider.maxValue = comboTimer;
    }

    private void Update()
    {
        currentTimer -= Time.deltaTime;
        UpdateSliderValue(currentTimer);
        if (currentTimer <= 0)
        {
            currentCombo = 0;
            comboSlider.gameObject.SetActive(false);
            comboText.gameObject.SetActive(false);
        }
    }

    public float GetCombo()
    {
        return currentCombo * 0.1f;
    }

    private void OnGemRemoved(int amount)
    {
        currentTimer = comboTimer;
        currentCombo++;

        comboText.gameObject.SetActive(true);
        comboSlider.gameObject.SetActive(true);
        comboText.text = comboPrefix + currentCombo;
    }

    private void UpdateSliderValue(float value)
    {
        comboSlider.value = value;
    }
}
