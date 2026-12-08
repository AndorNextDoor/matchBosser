using UnityEngine;

public class EnemiesManager : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject[] enemies;
    private int currentEnemyId = 0;
    private Enemy currentEnemy;

    private void Start()
    {
        SpawnEnemy();
        scoreManager.onScoreChange += OnScoreChange;
    }

    private void OnScoreChange(int damage)
    {
        if (currentEnemy == null)
            return;

        currentEnemy.ChangeHealth(-damage);
    }

    private void SpawnEnemy()
    {
        if (Enemy.Instance == null)
        {
            currentEnemy = GameObject.Instantiate(enemies[currentEnemyId]).GetComponent<Enemy>();
            currentEnemy.OnDeath += EnemyOnDeath;
        }
    }

    private void EnemyOnDeath()
    {
        currentEnemyId++;
        currentEnemy.OnDeath -= EnemyOnDeath;

        Invoke("SpawnEnemy", 1.5f);
    }
}
