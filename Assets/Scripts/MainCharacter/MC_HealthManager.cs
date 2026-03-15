using UnityEngine;

public class MC_HealthManager : MonoBehaviour
{
    private float health;
    private MC_StatisticsManager statisticsManager;

    private void Awake()
    {
        // Test
        health = 150f;
    }

    public float Health
    {
        get
        {
            return health;
        }
        set
        {
            if (value <= 0)
            {
                Die();
            }
            else if (value > statisticsManager.MaxHealth)
            {
                health = statisticsManager.MaxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    public void TakeDamage(float value)
    {
        // Add damage modifiers
        float finalDamage = value;
        Health -= finalDamage;
    }

    private void Die()
    {
        Debug.Log("Player has died.");
    }
}