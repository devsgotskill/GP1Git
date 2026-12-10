using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Scorpion : MonoBehaviour, IWeapon
{
    private Player _player;
    private enum WeaponState
    {
        ReadyToFire,
        ShotCooldown,
        Reloading,
    }

    [SerializeField] private int _extraAmmo;
    private readonly int _maxExtraAmmo = 120;
    private readonly int _maxAmmo = 30;
    private int _currentAmmo;
    [SerializeField] private float _timeToReloadMagazine = 3.0f;
    [SerializeField] private float _shotCooldownLength = 0.07f;
    [SerializeField] private int _shotDamage = 5;
    [SerializeField] private Animator _skAnimation;
    private float _elapsedTimeReloading = 0.0f;
    private float _elapsedTimeCoolingDownShot = 0.0f;
    private WeaponState _weaponState = WeaponState.ReadyToFire;
    string IWeapon.Name => "Scorpion";

    public IDamageable currentDamageable;
    Vector3? hitPos = null;

    private PlayerInputActions _inputActions;

    private void Awake()
    {
        _inputActions = new PlayerInputActions();

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasSavedData())
        {
            _currentAmmo = GameDataManager.Instance.CurrentScorpionAmmo;
            _extraAmmo = GameDataManager.Instance.ReserveScorpionAmmo;
        }
        else
        {
            _currentAmmo = 0;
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


    void Start()
    {
        // this needs to be set as initialize potentially, or just set this in the variables above.
        _skAnimation = GetComponent<Animator>();
        _player = GetComponentInParent<Player>();
    }

    public int CurrentAmmo()
    {
        return _currentAmmo;
    }

    public void SetCurrentAmmo(int currentAmmo)
    {
        _currentAmmo = currentAmmo;
    }

    public int ReserveAmmo()
    {
        return _extraAmmo;
    }

    public void SetReserveAmmo(int reserveAmmo)
    {
        _extraAmmo = reserveAmmo;
    }

    public void FireWeapon()
    {
        // If gun is reloading or ammo is 0
        if (!(_weaponState == WeaponState.ReadyToFire) || _currentAmmo == 0)
            return;

        _skAnimation.SetTrigger("SkShoot");
        _player.PlayScorpionShootSound();

        FearManager.Instance.TriggerScorpionRecoil();

        RectTransform crosshairRect = FearManager.Instance.GetCrosshair().GetComponent<RectTransform>();

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, crosshairRect.position);

        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray,
            out RaycastHit hit))
        {
            currentDamageable = hit.transform.gameObject.GetComponent<IDamageable>();
            hitPos = hit.point;

            currentDamageable?.TakeDamage(_shotDamage);
        }

        _currentAmmo--;

        _weaponState = WeaponState.ShotCooldown;
        _skAnimation.SetTrigger("Skidle");
    }

    public void Reload()
    {
        if (_currentAmmo != _maxAmmo)
        _skAnimation.SetTrigger("SkReload");
        _weaponState = WeaponState.Reloading;
        if (_extraAmmo == 0)
        {
            _skAnimation.SetBool("SkReloadable", false);
        }
        else
        {
            _skAnimation.SetBool("SkReloadable", true);
        }
    }

    public void AddAmmo(int amount = 30)
    {
        _extraAmmo += amount;
        if (_extraAmmo > _maxExtraAmmo)
            _extraAmmo = _maxExtraAmmo;
    }

    public void UpdateScorpion()
    {
        if (_weaponState == WeaponState.Reloading)
        {
            if (_extraAmmo == 0)
            {
                _skAnimation.SetTrigger("Skidle");
                _weaponState = WeaponState.ReadyToFire;

                return;
            }
            _elapsedTimeReloading += Time.deltaTime;

            if (_elapsedTimeReloading > _timeToReloadMagazine + FearManager.Instance.RevolverReloadOffset()
                && _currentAmmo < _maxAmmo)
            {
                _elapsedTimeReloading = 0.0f;
                _skAnimation.SetTrigger("Skidle");
                int bulletsToAdd = _maxAmmo - _currentAmmo;

                if (bulletsToAdd <= _extraAmmo)
                {
                    _currentAmmo += bulletsToAdd;
                    _extraAmmo -= bulletsToAdd;
                    _skAnimation.SetTrigger("Skidle");
                }
                else
                {
                    _currentAmmo += _extraAmmo;
                    _extraAmmo = 0;
                }
                
            }

            else if (_currentAmmo == _maxAmmo)
            _weaponState = WeaponState.ReadyToFire;
        }
        else if (_weaponState == WeaponState.ShotCooldown)
        {
            _elapsedTimeCoolingDownShot += Time.deltaTime;
            if (_elapsedTimeCoolingDownShot > _shotCooldownLength)
            {
                _weaponState = WeaponState.ReadyToFire;
                _elapsedTimeCoolingDownShot = 0.0f;
                _skAnimation.SetTrigger("Skidle");
            }
        }
    }

    public string CurrentAmmunition()
    {
        return _currentAmmo + " / " + _extraAmmo;
    }
}
