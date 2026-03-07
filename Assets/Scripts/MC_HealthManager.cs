using UnityEngine;

public class MC_HealthManager : MonoBehaviour
{
    private float health;
    private MC_StatisticsManager statisticsManager;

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

    private void Die()
    {
        Debug.Log("Player has died.");
    }
}