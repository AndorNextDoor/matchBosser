using System;
using System.Collections.Generic;
using UnityEngine;

public class MatchesRemover : MonoBehaviour
{
    private BoardManager boardManager;
    [SerializeField] private float timeToDestroy = 0.5f;
    public event Action<int> OnGemRemoved;
    public event Action<int, GemType> OnGemRemovedWithType;
    private void Awake()
    {
        boardManager = GetComponent<BoardManager>();
    }

    public void RemoveMatches(List<List<Gem>> matches)
    {
        foreach(List<Gem> gems in matches)
        {
            Debug.Log("COMBO " + gems.Count);
            foreach (Gem gem in gems)
            {
                boardManager.RemoveGemFromPosition(gem.x, gem.y);

                if (gem == null)
                    return;

                gem.SpawnVFX();
                gem.PlaySFX();
                Destroy(gem.gameObject, timeToDestroy);
                //
            }
            OnGemRemoved?.Invoke(gems.Count);
            OnGemRemovedWithType?.Invoke(gems.Count, gems[0].Type);
        }
    }
}
