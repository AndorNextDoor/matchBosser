using System;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class GravityManager : MonoBehaviour
{
    [SerializeField] public float gemRangeMultiplier;
    [SerializeField] public float gemStartingX;
    [SerializeField] public float gemStartingY;

    private BoardManager boardManager;

    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();
    }

    public void DropColumns()
    {
        int cols = boardManager.Columns;
        int rows = boardManager.Rows;
        for (int x = 0; x < cols; x++)
        {
            for (int y = 1; y < rows; y++)
            {
                Gem currentGem = boardManager.GetGem(x,y);
                if (currentGem == null)
                    continue;

                int lowestEmptyY = y;

                for (int i = y; i >= 0; i--)
                {
                    if (boardManager.GetGem(x, i) == null)
                        lowestEmptyY = i;
                }

                if (lowestEmptyY == y)
                    continue;

                boardManager.RemoveGemFromPosition(x, y);
                boardManager.SetGem(currentGem, x, lowestEmptyY);

                currentGem.y = lowestEmptyY;

                SetGemPosition(currentGem, x, lowestEmptyY, false);
            }
        }
    }

    public void SetGemPosition(Gem gem, int x, int y)
    {
        gem.SetGemPosition(new Vector2(x * gemRangeMultiplier + gemStartingX, (y) * gemRangeMultiplier + gemStartingY), false);
    }

    public void SetGemPosition(Gem gem, int x, int y, bool teleportX)
    {
        gem.SetGemPosition(new Vector2(x * gemRangeMultiplier + gemStartingX, (y) * gemRangeMultiplier + gemStartingY), teleportX);
    }
}
