using System;
using UniRx;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private GameView _gameView;
    private GameModel _gameModel;

    private SavesData _saveData;

    private Subject<Unit> OnClikcStream = new Subject<Unit>();

    private void Start()
    {
        _gameModel = new GameModel();
        _gameModel.Upgrades = new ReactiveCollection<Upgrade>(_gameView.Upgrades);

        LoadGame();

        foreach (var upgrade in _gameModel.Upgrades)
        {
            ReactiveCommand<Unit> BuyUpgradeCommand = _gameModel.Gold.Select(x => x >= upgrade.UpgradeCost).ToReactiveCommand();
            BuyUpgradeCommand.Subscribe(_ => BuyUpgrade(upgrade));
            BuyUpgradeCommand.BindTo(upgrade.UpgradeButton);
        }

        ReactiveCommand<Unit> prestigeCommand = _gameModel.Gold.Select(x => x >= _gameModel.PrestigeCost).ToReactiveCommand();
        prestigeCommand.Subscribe(_ => Prestige());
        prestigeCommand.BindTo(_gameView.PrestigeButton);

        _gameModel.Gold.Subscribe(_ => { _gameView.GoldText.text = _gameModel.Gold.Value.ToString(); SaveGame(); }).AddTo(this);

        OnClikcStream.Subscribe
            (_ => _gameModel.Gold.Value += Mathf.RoundToInt(_gameModel.GoldPerClick.Value * Mathf.Pow(2, _gameModel.PrestigeLevel)))
            .AddTo(this);

        _gameView.ClickButton.OnClickAsObservable().Subscribe(_ => 
        { 
            OnClikcStream.OnNext(Unit.Default);
            _gameView.OnButtonClick(); 
        }).AddTo(this);

        var cpsStream = Observable.Interval(TimeSpan.FromSeconds(1.0f));
        cpsStream.Subscribe
            (_ => _gameModel.Gold.Value += Mathf.RoundToInt(_gameModel.GoldPerSecond.Value * Mathf.Pow(2, _gameModel.PrestigeLevel)))
            .AddTo(this);

        Observable.Interval(TimeSpan.FromSeconds(30.0f)).Subscribe(_ => SaveGame()).AddTo(this);
    }

    private void Prestige()
    {
        _gameModel.Gold.Value = 0;
        _gameModel.GoldPerClick.Value = 1;
        _gameModel.GoldPerSecond.Value = 0;

        _gameModel.UpdatePrestige();

        for (int i = 0; i < _gameModel.Upgrades.Count; i++)
        {
            _gameModel.Upgrades[i].UpgradeLevel = 0;
            _gameModel.Upgrades[i].UpdateCost();
        }
        _gameView.PrestigeCostText.text = _gameModel.PrestigeCost.ToString();
    }

    public void BuyUpgrade(Upgrade upgrade)
    {
        _gameModel.Gold.Value -= upgrade.UpgradeCost;
        _gameModel.GoldPerClick.Value += upgrade.UpgradeIncreaseValuePerClick;
        _gameModel.GoldPerSecond.Value += upgrade.UpgradeIncreaseValuePerSecond;

        upgrade.UpgradeLevel += 1;
        upgrade.UpdateCost();
    }

    private void LoadGame() 
    {
        _saveData = SaveController.LoadGame();

        _gameModel.Gold.Value = _saveData.Gold;
        _gameModel.GoldPerClick.Value = _saveData.GoldPerClick;
        _gameModel.GoldPerSecond.Value = _saveData.GoldPerSecond;
        _gameModel.PrestigeLevel = _saveData.PrestigeLevel;

        if(_saveData.UpgradeLevels == null)
        {
            _saveData.UpgradeLevels = new int[_gameModel.Upgrades.Count];
        }
        else
        {
            for (int i = 0; i < _gameModel.Upgrades.Count; i++)
            {
                _gameModel.Upgrades[i].UpgradeLevel = _saveData.UpgradeLevels[i];
                _gameModel.Upgrades[i].UpdateCost();
            }
        } 
    }

    private void SaveGame()
    {
        _saveData.Gold = _gameModel.Gold.Value;
        _saveData.GoldPerClick = _gameModel.GoldPerClick.Value;
        _saveData.GoldPerSecond = _gameModel.GoldPerSecond.Value;
        _saveData.PrestigeLevel = _gameModel.PrestigeLevel;

        _saveData.UpgradeLevels = new int[_gameModel.Upgrades.Count]; 

        for (int i = 0; i < _gameModel.Upgrades.Count; i++)
        {
            _saveData.UpgradeLevels[i] = _gameModel.Upgrades[i].UpgradeLevel;
        }

        SaveController.SaveGame(_saveData);
    }
}
