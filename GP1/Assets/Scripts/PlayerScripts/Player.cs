using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Image = UnityEngine.UI.Image;

public class Player : MonoBehaviour, IDamageable
{
    private int _health;
    private int _maxHealth;

    private int _revolverExtraAmmo;
    private int _maxRevolverAmmo;

    private int _scorpionExtraAmmo;
    private int _maxScorpionAmmo;

    [SerializeField] private Revolver _revolver;
    [SerializeField] private Scorpion _scorpion;

    [SerializeField] private List<IWeapon> _weapons = new List<IWeapon>();
    [SerializeField] private IWeapon _currentWeapon;

    [SerializeField] private Flashlight _flashlight;
    [SerializeField] private GameObject _vignetteVolume;

    public SkinnedMeshRenderer RevolverSkin;
    public SkinnedMeshRenderer SkorpionSkin;

    private PlayerInputActions _inputActions;
    private PlayerMovement _playerMovement;
    private bool HasScorpionUnlocked => GameDataManager.Instance != null && GameDataManager.Instance.HasScorpion;

    [Header("Weapon Audio")]
    [SerializeField] private AudioSource weaponAudioSource;
    [SerializeField] private AudioClip revolverShootSound;
    [SerializeField] private AudioClip revolverCockSound;
    [SerializeField] private AudioClip scorpionShootSound;

    public void PlayRevolverShootSound()
    {
        weaponAudioSource.PlayOneShot(revolverShootSound);
    }

    public void PlayRevolverCockSound()
    {
        weaponAudioSource.PlayOneShot(revolverCockSound);
    }

    public void PlayScorpionShootSound()
    {
        weaponAudioSource.PlayOneShot(scorpionShootSound);
    }

    private void Awake()
    {
        _maxHealth = 100;
        _health = _maxHealth;

        _inputActions = new PlayerInputActions();
        _playerMovement = GetComponent<PlayerMovement>();

        _revolver.SetCurrentAmmo(12);
        _revolver.SetReserveAmmo(24);

        if (GameDataManager.Instance != null)
        {

            if (GameDataManager.Instance.HasSavedData())
            {
                _health = GameDataManager.Instance.Health;

                _revolver.SetCurrentAmmo(GameDataManager.Instance.CurrentAmmo);
                _revolver.SetReserveAmmo(GameDataManager.Instance.ReserveAmmo);

                _scorpion.SetCurrentAmmo(GameDataManager.Instance.CurrentScorpionAmmo);
                _scorpion.SetReserveAmmo(GameDataManager.Instance.ReserveScorpionAmmo);
            }
        }

        _weapons.Add(_revolver);
        _weapons.Add(_scorpion);

        _currentWeapon = _revolver;

        Debug.Log("Player initialized. Has Scorpion: " + HasScorpionUnlocked);
    }

    private void Start()
    {
        if (GameDataManager.Instance != null)
        {

            if (!GameDataManager.Instance.HasSavedData())
            {
                SavePlayerData();
            }
        }

        RevolverSkin.enabled = true;
        SkorpionSkin.enabled = false;

        Debug.Log("Player initialized. Has Scorpion: " + HasScorpionUnlocked);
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
            _currentWeapon = _revolver;
            RevolverSkin.enabled = true;
            SkorpionSkin.enabled = false;
            Debug.Log("Switched to Revolver");
        }

        if (_inputActions.Player.SwitchScorpion.WasPressedThisFrame())
        {
            Debug.Log("Scorpion switch pressed. Ownership: " + HasScorpionUnlocked);

            if (HasScorpionUnlocked)
            {
                _currentWeapon = _scorpion;
                RevolverSkin.enabled = false;
                SkorpionSkin.enabled = true;
                Debug.Log("Switched to Scorpion");
            }
            else
            {
                Debug.Log("Cannot switch to Scorpion. Weapon not unlocked!");
            }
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

        if (_health > 0 && _health <= 25)
        {
            _vignetteVolume.SetActive(true);
        }
        else
        {
            _vignetteVolume.SetActive(false);
        }

        if (_health <= 0)
        {
            SceneManager.LoadScene("Scenes/LoseScreen");
            return;
        }

        _revolver.UpdateRevolver();
        _scorpion.UpdateScorpion();
        _flashlight.UpdateFlashlight();
    }

    public void SavePlayerData()
    {
        GameDataManager.Instance.SavePlayerData(
            _health,
            _revolver.CurrentAmmo(),
            _revolver.ReserveAmmo(),
            _scorpion.CurrentAmmo(),
            _scorpion.ReserveAmmo()
        );
    }

    public void UnlockScorpion()
    {
        GameDataManager.Instance.UnlockScorpion();

        _scorpion.SetCurrentAmmo(30);
        _scorpion.SetReserveAmmo(60);

        Debug.Log("Scorpion unlocked!");
    }

    public bool HasScorpion()
    {
        return HasScorpionUnlocked;
    }

    public void AddBattery()
    {
        _flashlight.AddBattery();
    }

    public void AddAmmo()
    {
        _revolver.AddAmmo();

        if (HasScorpionUnlocked)
        {
            _scorpion.AddAmmo();
        }
    }
    public void AddScorpionAmmo()
    {
    }

    public void AddHealth(int healthAmount = 50)
    {
        _health += healthAmount;

        if (_health > _maxHealth)
        {
            _health = _maxHealth;
        }
    }

    public void TakeDamage(int damage_taken)
    {
        _health -= damage_taken;
    }

    public void TakeDamage(int damage_taken, Vector3 attackerPosition)
    {
        _health -= damage_taken;

        if (_playerMovement != null)
        {
            _playerMovement.ApplyKnockback(attackerPosition);
        }
    }

    public string CurrentAmmunition()
    {
        return _currentWeapon.CurrentAmmunition();
    }
}