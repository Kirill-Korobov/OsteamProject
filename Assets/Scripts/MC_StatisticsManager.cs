using UnityEngine;

public class MC_StatisticsManager : MonoBehaviour
{
    private float maxHealth, maxEnergy;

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