using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private float _currentBatteryLife = 1.0f;
    [SerializeField] private float _maxBatteryLife = 1.0f;
    [SerializeField] private float _batteryPickupAmount = 0.5f;
    [SerializeField] private float _batteryDrainSpeed = 1.0f;
    [SerializeField] private float _fearReductionSpeedMultiplier = 25.0f;
    [SerializeField] private float _fearIncreaseSpeedMultiplier = 25.0f;

    [SerializeField] private Light _lightSource;
    [SerializeField] private float _lightWaverCooldown = 0.2f;
    private float _lightWaverDelta;
    private float _lastLightValue, _nextLightValue;


    private FlashlightActive _lightSourceActive;
    private enum FlashlightActive
    {
        On,
        Off,
    }

    private PlayerInputActions _inputActions;

    private void Awake()
    {
        _inputActions = new PlayerInputActions();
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
        _nextLightValue = 0.0f;
        _lastLightValue = 0.0f;

        _currentBatteryLife = _maxBatteryLife;
        _lightSourceActive = FlashlightActive.Off;
        _lightSource.enabled = false;
    }

    public void AddBattery()
    {
        _currentBatteryLife += _batteryPickupAmount;
        if (_currentBatteryLife > _maxBatteryLife)
            _currentBatteryLife = _maxBatteryLife;
    }

    public void UpdateFlashlight()
    {
        if (_lightSource.isActiveAndEnabled)
        {
            if (_currentBatteryLife > 0.0f)
            {
                _currentBatteryLife -= _batteryDrainSpeed * Time.deltaTime;
                FearManager.Instance.DecreaseFearOverTime(_fearReductionSpeedMultiplier);
                _lightWaverDelta += Time.deltaTime;
                if (_currentBatteryLife < 0.25f)
                {
                    _lightSource.intensity = Mathf.Lerp(_lastLightValue, _nextLightValue,
                                                        _lightWaverDelta / _lightWaverCooldown);
                    if (_lightWaverDelta >= _lightWaverCooldown)
                    {
                        _lastLightValue = _nextLightValue;
                        _nextLightValue = Random.Range(5f, 20f);


                        _lightWaverDelta = 0;
                    }
                }
            }
            else
            {
                _lightSourceActive = FlashlightActive.Off;
                _lightSource.enabled = false;

            }
        }
        else
            FearManager.Instance.IncreaseFearOverTime(_fearIncreaseSpeedMultiplier);
    }

    public void ToggleFlashlight()
    {
        if (_lightSourceActive == FlashlightActive.On)
        {
            _lightSourceActive = FlashlightActive.Off;
            _lightSource.enabled = false;
        }

        else
        {
            _lightSourceActive = FlashlightActive.On;
            _lightSource.enabled = true;
        }
    }
}
