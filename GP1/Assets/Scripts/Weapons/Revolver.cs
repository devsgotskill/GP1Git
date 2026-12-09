using UnityEngine;

public class Revolver : MonoBehaviour, IWeapon
{
    private enum WeaponState
    {
        ReadyToFire,
        ShotCooldown,
        Reloading,
    }

    [SerializeField] private int _extraAmmo, _maxExtraAmmo;
    private readonly int _maxAmmo = 6;
    private int _currentAmmo;

    [SerializeField] private float _timeToReloadBullet = 1.0f;
    [SerializeField] private float _shotCooldownLength = 1.2f;
    [SerializeField] private int _shotDamage = 10;
    //[SerializeField] private Animator _gunAnimation;

    private float _elapsedTimeReloading = 0.0f;
    private float _elapsedTimeCoolingDownShot = 0.0f;

    private WeaponState _weaponState = WeaponState.ReadyToFire;

    string IWeapon.Name => "Revolver";

    public IDamageable currentDamageable;
    Vector3? hitPos = null;
    void Start()
    {
        // this needs to be set as initialize potentially, or just set this in the variables above.
        _currentAmmo = _maxAmmo;
        //_gunAnimation = GetComponent<Animator>();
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

    private void Awake()
    {
        if (GameDataManager.Instance != null && GameDataManager.Instance.HasSavedData())
        {
            _currentAmmo = GameDataManager.Instance.CurrentAmmo;
            _extraAmmo = GameDataManager.Instance.ReserveAmmo;
        }
        else
        {
            _currentAmmo = _maxAmmo;
        }
    }

    public void FireWeapon()
    {
        if (_weaponState == WeaponState.ReadyToFire && _currentAmmo == 0)
        {
            _weaponState = WeaponState.Reloading;
        }
        if (_weaponState == WeaponState.Reloading && _currentAmmo > 0)
        {
            _weaponState = WeaponState.ReadyToFire;
            _elapsedTimeReloading = 0.0f;
            _elapsedTimeCoolingDownShot = 0.0f;
        }

        if (_weaponState != WeaponState.ReadyToFire || _currentAmmo == 0)
            return;

        //_gunAnimation.SetTrigger("boom");

        FearManager.Instance.TriggerRevolverRecoil();

        RectTransform crosshairRect = FearManager.Instance.GetCrosshair().GetComponent<RectTransform>();

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, crosshairRect.position);

        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            currentDamageable = hit.transform.gameObject.GetComponent<IDamageable>();
            hitPos = hit.point;

            currentDamageable?.TakeDamage(_shotDamage);
        }

        _currentAmmo--;

        //_gunAnimation.SetTrigger("idle");

        _weaponState = WeaponState.ShotCooldown;
    }

    public void Reload()
    {
        if (_currentAmmo != _maxAmmo && _extraAmmo > 0)
            _weaponState = WeaponState.Reloading;
    }

    public void AddAmmo(int amount = 12)
    {
        _extraAmmo += amount;

        if (_extraAmmo > _maxExtraAmmo)
            _extraAmmo = _maxExtraAmmo;
    }
    public void UpdateRevolver()
    {
        if (_weaponState == WeaponState.Reloading)
        {
            if (_extraAmmo == 0)
            {
                _weaponState = WeaponState.ReadyToFire;
                return;
            }

            _elapsedTimeReloading += Time.deltaTime;


            if (_elapsedTimeReloading > _timeToReloadBullet + FearManager.Instance.RevolverReloadOffset() 

                && _currentAmmo < _maxAmmo)
            {
                _elapsedTimeReloading = 0.0f;
                _currentAmmo++;
                _extraAmmo--;
            }
            else if (_currentAmmo == _maxAmmo)

            {
                _weaponState = WeaponState.ReadyToFire;
            }
        }
        else if (_weaponState == WeaponState.ShotCooldown)
        {
            _elapsedTimeCoolingDownShot += Time.deltaTime;

            if (_elapsedTimeCoolingDownShot > _shotCooldownLength)
            {
                _weaponState = WeaponState.ReadyToFire;
                _elapsedTimeCoolingDownShot = 0.0f;
            }
        }
    }

    public string CurrentAmmunition()
    {
        return _currentAmmo + " / " + _extraAmmo;
    }
}
