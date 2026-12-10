using System.Collections;
using UnityEngine;

public class SlidingAutoDoor : MonoBehaviour
{
    [SerializeField] private GameObject _leftDoor;
    [SerializeField] private GameObject _rightDoor;

    private enum DoorState
    {
        Opening,
        Open,
        Closing,
        Closed,
    }

    private DoorState _state;

    private bool _closeAfter;

    private float _localZLeftStart, _localZLeftEnd;
    private float _localZRightStart, _localZRightEnd;

    private float _elapsedTime, _timeToOpen;


    private void OnEnable()
    {
        Register();
    }
    private IEnumerator RetryRegistration()
    {
        yield return null;

        if (GameManager.Instance != null)
            GameManager.Instance.AddAutoDoor(this);
    }

    private void Register()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddAutoDoor(this);
        }
        else
        {
            StartCoroutine(RetryRegistration());
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _state = DoorState.Closed;

        _closeAfter = false;

        _localZLeftStart = _leftDoor.transform.localPosition.z;
        _localZLeftEnd = _localZLeftStart + 1.5f;

        _localZRightStart = _rightDoor.transform.localPosition.z;
        _localZRightEnd = _localZRightStart - 1.5f;

        _elapsedTime = 0;
        _timeToOpen = 0.5f;
    }

    public virtual void UpdateAutoDoor()
    {
        if (_state == DoorState.Opening || _state == DoorState.Closing)
            _elapsedTime += Time.deltaTime;

        if (_state == DoorState.Opening && _elapsedTime <= _timeToOpen)
        {
            _leftDoor.transform.localPosition = new Vector3(_leftDoor.transform.localPosition.x, _leftDoor.transform.localPosition.y,
                Mathf.Lerp(_localZLeftStart, _localZLeftEnd, _elapsedTime / _timeToOpen));

            _rightDoor.transform.localPosition = new Vector3(_rightDoor.transform.localPosition.x, _rightDoor.transform.localPosition.y,
                Mathf.Lerp(_localZRightStart, _localZRightEnd, _elapsedTime / _timeToOpen));

        }
        if (_state == DoorState.Opening && _elapsedTime > _timeToOpen)
        {
            _state = DoorState.Open;
            _elapsedTime = 0f;
        }

        if (_state == DoorState.Closing && _elapsedTime <= _timeToOpen)
        {
            _leftDoor.transform.localPosition = new Vector3(_leftDoor.transform.localPosition.x, _leftDoor.transform.localPosition.y,
                Mathf.Lerp(_localZLeftEnd, _localZLeftStart, _elapsedTime / _timeToOpen));

            _rightDoor.transform.localPosition = new Vector3(_rightDoor.transform.localPosition.x, _rightDoor.transform.localPosition.y,
                Mathf.Lerp(_localZRightEnd, _localZRightStart, _elapsedTime / _timeToOpen));

        }
        if (_state == DoorState.Closing && _elapsedTime > _timeToOpen)
        {
            _state = DoorState.Closed;
            _elapsedTime = 0f;
        }

        if (_closeAfter && _state == DoorState.Open)
            _state = DoorState.Closing;



    }

    private void OnTriggerEnter(Collider other)
    {
        if (_state == DoorState.Closed)
            _state = DoorState.Opening;
        _closeAfter = false;
    }

    private void OnTriggerStay(Collider other)
    {
        _closeAfter = false;
    }

    private void OnTriggerExit(Collider other)
    {
        _closeAfter = true;
    }
}
