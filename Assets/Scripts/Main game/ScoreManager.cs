using System;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public event Action<int> onScoreChange;
    public static ScoreManager Instance;
    [SerializeField] private TextMeshProUGUI scoreText;
    private int score = 0;

    [SerializeField] private MatchesRemover matchesRemover;
    [SerializeField] private ComboManager comboManager;
    private void Awake()
    {
        comboManager = GetComponent<ComboManager>();

        if (Instance != null)
        {
            Destroy(Instance);
        }
        Instance = this;

        matchesRemover.OnGemRemoved += OnGemRemoved;
    }

    private void OnGemRemoved(int amount)
    {
        int amountAdded = ((int)(amount + amount * comboManager.GetCombo()));
        score +=  amountAdded;
        scoreText.text = score.ToString();
        onScoreChange?.Invoke(amountAdded);
    }   

    public int GetScore()
    {
        return score;
    }
}
