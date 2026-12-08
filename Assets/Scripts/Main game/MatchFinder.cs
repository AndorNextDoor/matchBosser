using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MatchFinder : MonoBehaviour
{
    private BoardManager boardManager;

    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();
    }
    public List<List<Gem>> FindMatches()
    {
        List<List<Gem>> horizontalGroups = FindHorizontalRuns();
        List<List<Gem>> verticalGroups = FindVerticalRuns();

        return MergeRuns(horizontalGroups, verticalGroups);
    }

    public List<List<Gem>> FindHorizontalRuns()
    {
        int rows = boardManager.Rows;
        int cols = boardManager.Columns;
        List<List<Gem>> horizontalGroups = new();
        List<Gem> currentMatches = new List<Gem>();


        for (int y = 0; y < rows; y++)
        {
            currentMatches.Clear();

            for (int x = 0; x < cols; x++)
            {
                Gem gem = boardManager.GetGem(x, y);
                ExtendCurrentRun(gem, currentMatches, horizontalGroups);
            }

            if (currentMatches.Count >= 3)
                horizontalGroups.Add(new List<Gem>(currentMatches));
        }

        return horizontalGroups;
    }

    public List<List<Gem>> FindVerticalRuns()
    {
        int rows = boardManager.Rows;
        int cols = boardManager.Columns;
        List<List<Gem>> verticalGroups = new();
        
        List<Gem> currentMatches = new List<Gem>();
        for (int x = 0; x < cols; x++)
        {
            currentMatches.Clear();

            for (int y = 0; y < rows; y++)
            {
                Gem gem = boardManager.GetGem(x, y);
                ExtendCurrentRun(gem, currentMatches, verticalGroups);
            }
            if (currentMatches.Count >= 3)
                verticalGroups.Add(new List<Gem>(currentMatches));
        }

        return verticalGroups;
    }

    private void ExtendCurrentRun(Gem gem, List<Gem> currentRun, List<List<Gem>> groups)
    {
        if (currentRun.Count == 0)
        {
            currentRun.Add(gem);
        }
        else if (currentRun[0].Type == gem.Type)
        {
            currentRun.Add(gem);
        }
        else
        {
            if (currentRun.Count >= 3)
                groups.Add(new List<Gem>(currentRun));

            currentRun.Clear();
            currentRun.Add(gem);
        }
    }

    private List<List<Gem>> MergeRuns(List<List<Gem>> horizontalGroups, List<List<Gem>> verticalGroups)
    {
        List<List<Gem>> mergedRuns = new();
        HashSet<List<Gem>> usedVerticalGroups = new();

        foreach (List<Gem> horizontal in horizontalGroups)
        {
            HashSet<Gem> finalGroups = new();
            finalGroups.Clear();
            foreach (Gem hGem in horizontal)
            {
                finalGroups.Add(hGem);
                foreach (List<Gem> vertical in verticalGroups)
                {
                    if (vertical.Contains(hGem))
                    {
                        foreach (Gem vGem in vertical)
                        {
                            finalGroups.Add(vGem);
                        }
                        usedVerticalGroups.Add(vertical);
                    }
                }
            }
            mergedRuns.Add(finalGroups.ToList());
        }

        foreach (List<Gem> vertical in usedVerticalGroups)
        {
            verticalGroups.Remove(vertical);
        }

        foreach (List<Gem> verticalNonMergeed in verticalGroups)
        {
            mergedRuns.Add(verticalNonMergeed);
        }

        return mergedRuns;
    }

    public bool IsGemPartOfAnyMatch(int x, int y)
    {
        var matches = FindMatches();

        Gem neededGem = boardManager.GetGem(x, y);

        foreach (List<Gem> gems in matches)
        {
            if (gems.Contains(neededGem))
                return true;
        }

        return false;
    }

}
