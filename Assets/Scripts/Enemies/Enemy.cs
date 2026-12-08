using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static Enemy Instance;
    public event Action OnDeath;
    public event Action<int, int> OnHealthChange;

    [SerializeField] private int maxHealth;
    private int health;


    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance);
        }

        Instance = this;
    }

    private void Start()
    {
        health = maxHealth;
        OnHealthChange?.Invoke(health, maxHealth);
    }

    public void ChangeHealth(int amount)
    {
        health += amount;

        OnHealthChange?.Invoke(health, maxHealth);
        if(health <= 0)
        {
            OnDeath?.Invoke();
            //Die everything
            Destroy(gameObject, .5f);
        }
    }
}
