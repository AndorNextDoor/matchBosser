using UnityEngine;

public class WinManager : MonoBehaviour
{
    public bool gameIsRunning;

    public void EndGame(bool win)
    {
        gameIsRunning = false;
    }

    public void OnGameStart()
    {
        gameIsRunning = true;
    }
}
