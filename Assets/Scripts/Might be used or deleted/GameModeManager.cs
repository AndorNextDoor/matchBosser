using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameModeManager : MonoBehaviour
{
    [SerializeField] private Transform levelParent;
    [SerializeField] private GameObject levelButtonPrefab;
    [SerializeField] private Image levelPreview;
    [SerializeField] private Sprite endlessModeSprite;

    [SerializeField] private Level[] levels;
    private Level currentLevel;
    
    public bool endlessMode = false;

    [SerializeField] private UiManager uiManager;

    //IDK if this is gonna be good but i will leave it for now
    [SerializeField] private GameObject mainGame;
    [SerializeField] private WinManager winManager;

    private void Start()
    {
        GenerateLevels();
    }

    private void GenerateLevels()
    {
        foreach(Transform child in levelParent)
        {
            Destroy(child.gameObject);  
        }

        for (int i = 0; i < levels.Length; i++)
        {
            int levelIndex = i;
            GameObject level = Instantiate(levelButtonPrefab, levelParent);
            Button levelButton = level.GetComponentInChildren<Button>();
            level.transform.GetChild(0).GetComponent<Image>().sprite = levels[levelIndex].levelPreview;

            level.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = levelIndex.ToString();
            levelButton.onClick.AddListener(() =>  SetLevel(levelIndex));

        }
    }
    public void SetLevel(int levelId)
    {
        Debug.Log(levelId);

        currentLevel = levels[levelId];
        Debug.Log(currentLevel.levelGenerationString);
        levelPreview.sprite = currentLevel.levelPreview;

        endlessMode = false;
    }

    public void SetEndlessMode()
    {
        currentLevel = null;
        endlessMode = true;
        levelPreview.sprite = endlessModeSprite;
    }

    public void Play()
    {
        if (endlessMode)
        {
            //Start endless mode
            //uiManager.OnGameStart();
            //winManager.OnGameStart();
            mainGame.SetActive(true);
        }

        if (currentLevel == null)
            return;

        LevelCompletionManager.Instance.SetLevelStats(currentLevel);

        //Then we have the level 
        // Send something in the board manager to somehow get the generated level

        //uiManager.OnGameStart();
        //winManager.OnGameStart();
        mainGame.SetActive(true);
    }
}


[System.Serializable]
public class Level
{
    //Could add timers and etc
    public string levelGenerationString;
    public Sprite levelPreview;

    public int score;
    public int matchesCount;
    public GemType gemTypeToWin = GemType.None;
    public float timer;
}

