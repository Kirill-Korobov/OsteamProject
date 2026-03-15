using UnityEngine;

public class MC_StatisticsManager : MonoBehaviour
{
    private float maxHealth, maxEnergy;

    private void Awake()
    {
        // Test
        maxHealth = 300f;
        maxEnergy = 100f;
    }

    public float MaxHealth
    {
        get
        {
            return maxHealth;
        }
        set
        {
            if (value > 0)
            {
                maxHealth = value;
            }
        }
    }

    public float MaxEnergy
    {
        get
        {
            return maxEnergy;
        }
        set
        {
            if (value > 0)
            {
                maxEnergy = value;
            }
        }
    }
}