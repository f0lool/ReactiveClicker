using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class GameModel
{
    public ReactiveProperty<int> Gold = new ReactiveProperty<int>(0);
    public ReactiveProperty<int> GoldPerClick = new ReactiveProperty<int>(1);
    public ReactiveProperty<int> GoldPerSecond = new ReactiveProperty<int>(0);

    public int PrestigeCost = 1000000;
    public int PrestigeLevel = 0;

    public ReactiveCollection<Upgrade> Upgrades;

    private int _firstPrestigeCost = 1000000;
    private float _prestigeCostModifier = 1.5f;

    public void UpdatePrestige()
    {
        PrestigeLevel += 1;
        PrestigeCost = Mathf.RoundToInt(_firstPrestigeCost * Mathf.Pow(_prestigeCostModifier, PrestigeLevel));
    }
}
