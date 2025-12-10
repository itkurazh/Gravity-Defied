using NaughtyAttributes;
using UnityEngine;

public sealed class Player : Character
{
    [BoxGroup("References"), SerializeField] private HandsView _handsView;
    [BoxGroup("References"), SerializeField] private WeaponLauncher _weaponLauncher;
    
    private IWeapon _weapon;
    private IInputControl _inputControl;

    override protected void Awake()
    {
        base.Awake();

        _weapon = _weaponLauncher;
        _inputControl = new InputStandalone();
    }
    
    public void ManualUpdate()
    {
        if(_inputControl.Move(out var direction))
            MoveTo(direction);
        
        if(_inputControl.Rotate(out var axis))
        {
            Rotate(axis);
            
            _handsView.Look(axis);
        }
            
        if(_inputControl.Fire())
            _weapon.Shoot();
    }
}