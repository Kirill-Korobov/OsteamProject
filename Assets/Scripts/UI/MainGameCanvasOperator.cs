using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainGameCanvasOperator : MonoBehaviour
{
    [SerializeField] private MC_HealthManager healthManager;
    [SerializeField] private MC_EnergyManager energyManager;
    [SerializeField] private MC_StatisticsManager statisticsManager;
    [SerializeField] private Image healthBarFilling, energyBarFilling;
    [SerializeField] private TMP_Text healthValueText, energyValueText;

    private void Update()
    {
        healthBarFilling.fillAmount = healthManager.Health / statisticsManager.MaxHealth;
        healthValueText.text = $"{Mathf.Ceil(healthManager.Health)} / {Mathf.Ceil(statisticsManager.MaxHealth)}";

        energyBarFilling.fillAmount = energyManager.Energy / statisticsManager.MaxEnergy;
        energyValueText.text = $"{Mathf.Ceil(energyManager.Energy)} / {Mathf.Ceil(statisticsManager.MaxEnergy)}";
    }
}
