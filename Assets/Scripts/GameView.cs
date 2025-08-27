using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

public class GameView : MonoBehaviour
{
    [SerializeField] private Button _clickButton;
    [SerializeField] private TMP_Text _goldText;
    [SerializeField] private TMP_Text _prestigeCostText;
    [SerializeField] private List<Upgrade> _upgrades;
    [SerializeField] private Button _prestigeButton;

    public Button ClickButton { get { return _clickButton; } }
    public TMP_Text GoldText { get { return _goldText; } }
    public List<Upgrade> Upgrades { get {  return _upgrades; } }
    public Button PrestigeButton { get { return _prestigeButton; } }
    public TMP_Text PrestigeCostText {  get { return _prestigeCostText;} }

    public void OnButtonClick()
    {
        _clickButton.gameObject.transform.DOShakeScale(0.1f);
    }
}
