using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class BoardResolver : MonoBehaviour
{
    private BoardManager boardManager;
    private MatchFinder matchFinder;
    private GravityManager gravityManager;
    private MatchesRemover matchesRemover;

    private bool isResolving;

    public bool IsResolving => isResolving;

    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();
        matchFinder = GetComponent<MatchFinder>();
        gravityManager = GetComponent<GravityManager>();
        matchesRemover = GetComponent<MatchesRemover>();
            
        boardManager.OnMatchesSwapped += StartResolvingBoard;
    }

    private void Start()
    {
        StartCoroutine(ResolveBoard());
    }

    private void StartResolvingBoard()
    {
        if (isResolving)
            return;

        StartCoroutine(ResolveBoard());
    }

    IEnumerator ResolveBoard()
    {
        while (true)
        {
            isResolving = true;

            yield return WaitForBoardToStopMoving();

            var matches = matchFinder.FindMatches();

            if (matches.Count == 0)
            {
                isResolving = false;
                break;
            }

            //Highlight(matches);

            yield return new WaitForSeconds(.25f);

            matchesRemover.RemoveMatches(matches);

            //Later add anim and then destroy GL

            yield return new WaitForSeconds(.1f);

            gravityManager.DropColumns();

            yield return WaitForBoardToStopMoving();

            boardManager.SpawnMatches();

            yield return WaitForBoardToStopMoving();
        }
    }

    private bool WaitForBoardToStopMoving()
    {
        int cols = boardManager.Columns;
        int rows = boardManager.Rows;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Gem gem = boardManager.GetGem(x, y);

                if (gem == null)
                    return false;

                if (gem.IsMoving)
                    return false;
            }
        }

        return true;
    }
}
