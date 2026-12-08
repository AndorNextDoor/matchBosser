using UnityEngine;

public class GameState : MonoBehaviour
{
    public static bool GameIsRunning = false;

    private void OnEnable()
    {
        GameIsRunning = true;
    }
}
