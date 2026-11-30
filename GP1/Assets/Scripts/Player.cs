using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField] private int _health;
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _revolverExtraAmmo;
    [SerializeField] private int _maxRevolverAmmo;

    [SerializeField] private Revolver _revolver;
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
        if (_inputActions.Player.Reload.WasPressedThisFrame())
        {
            _revolver.Reload();
            Debug.Log("Reloading weapon");
        }

        if (_inputActions.Player.Flashlight.WasPressedThisFrame())
        {
            _flashlight.ToggleFlashlight();
            Debug.Log("Toggle flashlight");
        }

        if (_inputActions.Player.Shoot.WasPressedThisFrame())
        {
            _revolver.FireWeapon();
            Debug.Log("SHOTS FIRED SHOTS FIRED");
        }

        if (_health <= 0)
        {
            SceneManager.LoadScene("Scenes/Menu");
            return;
        }

        _revolver.UpdateRevolver();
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
        return _revolver.Ammo();
    }
}
