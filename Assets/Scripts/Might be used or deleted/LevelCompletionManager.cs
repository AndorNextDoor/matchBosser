using TMPro;
using UnityEngine;

public class LevelCompletionManager : MonoBehaviour
{
    public static LevelCompletionManager Instance;  

    [SerializeField] private int score;
    [SerializeField] private int matchesCount;
    [SerializeField] GemType gemType = GemType.None;

    [SerializeField] private GameObject winloseParent;
    [SerializeField] private TextMeshProUGUI winloseText;


    [SerializeField] private float timer;
    private MatchesRemover matchesRemover;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
        }

        Instance = this;

        matchesRemover = GetComponent<MatchesRemover>();
    }

    private void Start()
    {
        matchesRemover.OnGemRemovedWithType += OnGemRemovedWithType;
    }

    private void Update()
    {
        if (timer <= 0)
            return;

        timer -= Time.deltaTime;

        if(timer <= 0)
        {
            winloseParent.SetActive(true);
            winloseText.text = "Lost";
        }
    }

    private void OnGemRemovedWithType(int count, GemType gemRemovedType)
    {
        ResolveMatchesCount(count, gemRemovedType);
        ResolveScore();
    }

    private void ResolveScore()
    {
        if (score == 0)
            return;

        if(ScoreManager.Instance.GetScore() >= score)
        {
            winloseParent.SetActive(true);
            winloseText.text = "Victory!";
        }
    }

    private void ResolveMatchesCount(int count, GemType gemRemovedType)
    {
        if (matchesCount == 0)
            return;

        if (gemType == GemType.None)
        {
            matchesCount -= count;
        }

        if (gemType == gemRemovedType)
        {
            matchesCount -= count;
        }

        if (matchesCount <= 0)
        {
            Debug.Log("Level Completed");
        }
    }

    public void SetLevelStats(Level level)
    {
        score = level.score;
        timer = level.timer;
        matchesCount = level.matchesCount;
        gemType = level.gemTypeToWin;
    }
}
