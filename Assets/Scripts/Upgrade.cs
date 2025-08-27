using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Upgrade : MonoBehaviour
{
    [SerializeField] private TMP_Text _upgradeName;
    [SerializeField] private TMP_Text _upgradeCost;

    public Button UpgradeButton;
    public int UpgradeFirstCost;
    public int UpgradeCost;
    public int UpgradeIncreaseValuePerSecond;
    public int UpgradeIncreaseValuePerClick;
    public float UpgradeCostModifier;
    public string UpgradeName;
    public int UpgradeLevel = 0;

    private void Start()
    {
        _upgradeName.text = UpgradeName;
        UpdateCost();
    }

    public void UpdateCost()
    {
        UpgradeCost = Mathf.RoundToInt(UpgradeFirstCost * Mathf.Pow(UpgradeCostModifier, UpgradeLevel));
        _upgradeCost.text = UpgradeCost.ToString();
    }
}
