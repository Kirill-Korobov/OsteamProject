using UnityEngine;

public class MC_EnergyManager : MonoBehaviour
{
    private float energy;
    private MC_StatisticsManager statisticsManager;

    private void Awake()
    {
        // Test
        energy = 67f;
    }

    public float Energy
    {
        get
        {
            return energy;
        }
        set
        {
            if (value < 0)
            {
                energy = 0;
            }
            else if (value > statisticsManager.MaxEnergy)
            {
                energy = statisticsManager.MaxEnergy;
            }
            else
            {
                energy = value;
            }
        }
    }
}
