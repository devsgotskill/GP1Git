using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField] private int _health;
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _revolverExtraAmmo;
    [SerializeField] private int _maxRevolverAmmo;
    [SerializeField] private int _scorpionExtraAmmo;
    [SerializeField] private int _maxScorpionAmmo;

    [SerializeField] private Revolver _revolver;
    [SerializeField] private Scorpion _scorpion;

    [SerializeField] private List<IWeapon> _weapons = new List<IWeapon>();
    [SerializeField] private IWeapon _currentWeapon;

    [SerializeField] private Flashlight _flashlight;

    private PlayerInputActions _inputActions;
    private void Start()
    {
        if (!GameDataManager.Instance.HasSavedData())
        {
            GameDataManager.Instance.SavePlayerData(_health, _revolver.CurrentAmmo(), _revolver.ReserveAmmo());
        }
    }

    private void Awake()
    {
        _inputActions = new PlayerInputActions();

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasSavedData())
        {
            _health = GameDataManager.Instance.Health;
        }

        _weapons.Add(_revolver);
        _weapons.Add(_scorpion);

        foreach (var weapon in _weapons)
            if (weapon.GetType() == typeof(Revolver))
                _currentWeapon = weapon;
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Player.Disable();
    }

    public void UpdatePlayer()
    {
        if (_inputActions.Player.SwitchRevolver.WasPressedThisFrame())
        {
            foreach (var weapon in _weapons)
                if (weapon.GetType() == typeof(Revolver))
                    _currentWeapon = weapon;
        }
        if (_inputActions.Player.SwitchScorpion.WasPressedThisFrame())
        {
            foreach (var weapon in _weapons)
                if (weapon.GetType() == typeof(Scorpion))
                    _currentWeapon = weapon;
        }


        if (_inputActions.Player.Reload.WasPressedThisFrame())
        {
            _currentWeapon.Reload();
            Debug.Log("Reloading weapon");
        }

        if (_inputActions.Player.Flashlight.WasPressedThisFrame())
        {
            _flashlight.ToggleFlashlight();
            Debug.Log("Toggle flashlight");
        }

        if (_inputActions.Player.Shoot.IsPressed())
        {
            _currentWeapon.FireWeapon();
        }

        if (_health <= 0)
        {
            SceneManager.LoadScene("Scenes/Menu");
            return;
        }

        _revolver.UpdateRevolver();
        _scorpion.UpdateScorpion();
        _flashlight.UpdateFlashlight();
    }

    public void SavePlayerData()
    {
        GameDataManager.Instance.SavePlayerData(_health, _revolver.CurrentAmmo(), _revolver.ReserveAmmo());
    }

    public void AddBattery()
    {
        _flashlight.AddBattery();
    }

    public void AddAmmo()
    {
        _revolver.AddAmmo();
        _scorpion.AddAmmo();
    }

    public void AddHealth(int healthAmount = 50)
    {
        _health += healthAmount;

        if (_health > _maxHealth) _health = _maxHealth;
    }

    public void TakeDamage(int damage_taken)
    {
        _health -= damage_taken;
    }

    public string CurrentAmmunition()
    {
        return _currentWeapon.CurrentAmmunition();
    }
}
