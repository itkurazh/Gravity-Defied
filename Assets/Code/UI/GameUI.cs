using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : BaseCanvasUI
{
    [BoxGroup("References"), SerializeField] private TMP_Text _txtValue;
    [BoxGroup("References"), SerializeField] private Slider _sliderSpeed;

    public override void Init(Canvas canvas)
    {
        base.Init(canvas);

        var config = Configs.Get<LauncherConfig>();
        
        _sliderSpeed.maxValue = config.MaxSpeed;
        _sliderSpeed.value = _sliderSpeed.minValue = config.MinSpeed;
        _sliderSpeed.onValueChanged.AddListener((value) =>
        {
            DisplayValue(value);
            GameEvents.OnChangeSpeedProjectline.Invoke(value);
        });
        
        DisplayValue(_sliderSpeed.value);
    }

    private void DisplayValue(float value)
    {
        _txtValue.text = $"{(int)value}";
    }
}