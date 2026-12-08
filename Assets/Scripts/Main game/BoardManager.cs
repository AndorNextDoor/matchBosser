using System;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private int rows;
    [SerializeField] private int cols;
    [SerializeField] private GemData[] gems;

    public int Rows => rows;
    public int Columns => cols;
    private Gem[,] board;

    public event Action OnMatchesSwapped;

    private MatchFinder matchFinder;
    private GravityManager gravityManager;

    private void Awake()
    {
        matchFinder = GetComponent<MatchFinder>();
        gravityManager = GetComponent<GravityManager>();
        board = new Gem[cols, rows];
    }

    private void Start()
    {
        SpawnMatches();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGeneration();
        }
    }
    public void RestartGeneration()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        board = new Gem[cols, rows];
        SpawnMatches();
    }

    public bool SwapMatches(Gem firstGem, int x, int y)
    {
        if (firstGem == null)
            return false;

        if (x >= cols || y >= rows)
            return false;

        if (x < 0 || y < 0)
            return false;
        
        int dx = Mathf.Abs(firstGem.x - x);
        int dy = Mathf.Abs(firstGem.y - y);

        if (dx + dy != 1)
            return false;

        Gem secondGem = board[x, y];

        if (secondGem == null) 
            return false;

        board[x, y] = firstGem;
        board[firstGem.x, firstGem.y] = secondGem;

        gravityManager.SetGemPosition(firstGem, x, y);
        gravityManager.SetGemPosition(secondGem, firstGem.x, firstGem.y);

        secondGem.x = firstGem.x;
        secondGem.y = firstGem.y;

        firstGem.x = x;
        firstGem.y = y;

        //Unswap
        if (matchFinder.IsGemPartOfAnyMatch(firstGem.x, firstGem.y))
        {
            OnMatchesSwapped?.Invoke();
            return true;
        }else if (matchFinder.IsGemPartOfAnyMatch(secondGem.x, secondGem.y))
        {
            OnMatchesSwapped?.Invoke();
            return true;
        }
        else
        {
            board[firstGem.x, firstGem.y] = secondGem;
            board[secondGem.x, secondGem.y] = firstGem;

            int newX = firstGem.x;
            int newY = firstGem.y;

            firstGem.x = secondGem.x;
            firstGem.y = secondGem.y;

            secondGem.x = newX;
            secondGem.y = newY;

            gravityManager.SetGemPosition(firstGem, firstGem.x, firstGem.y);
            gravityManager.SetGemPosition(secondGem, secondGem.x, secondGem.y);
        }

        return true;

    }

    public void SpawnMatches()
    {
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                if (board[x, y] != null)
                    continue;

                int random = UnityEngine.Random.Range(0, gems.Length);

                GameObject obj = Instantiate(gems[random].Prefab);
                obj.transform.parent = transform;
                Gem gem = obj.GetComponent<Gem>();

                gravityManager.SetGemPosition(gem, x, y, true);

                gem.x = x;
                gem.y = y;

                board[x, y] = gem;
            }
        }
    }

    public Gem GetGem(int x, int y)
    {
        if (x >= cols || y >= rows)
            return null;

        if (x < 0 || y < 0)
            return null;

        if (board == null)
            return null;

        return board[x, y];
    }

    public void SetGem(Gem gem, int x, int y)
    {
        board[x, y] = gem;
    }

    public void RemoveGemFromPosition(int x, int y)
    {
        board[x, y] = null;
    }

}


[System.Serializable]
public class GemData
{
    public int x;
    public int y;
    public GameObject Prefab;
}