using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthUi : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;

    private void Awake()
    {
        GetComponent<Enemy>().OnHealthChange += EnemyOnHealthChange;        
    }

    private void EnemyOnHealthChange(int health, int maxHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = health;
    }
}
