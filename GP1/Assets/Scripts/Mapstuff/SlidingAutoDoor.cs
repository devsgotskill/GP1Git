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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _state = DoorState.Closed;

        _closeAfter = false;

        _localZLeftStart = _leftDoor.transform.position.z;
        _localZLeftEnd = _localZLeftStart + 1.5f;

        _localZRightStart = _rightDoor.transform.position.z;
        _localZRightEnd = _localZRightStart - 1.5f;

        _elapsedTime = 0;
        _timeToOpen = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (_state == DoorState.Opening || _state == DoorState.Closing)
            _elapsedTime += Time.deltaTime;

        if (_state == DoorState.Opening && _elapsedTime <= _timeToOpen)
        {
            _leftDoor.transform.position = new Vector3(_leftDoor.transform.position.x, _leftDoor.transform.position.y,
                Mathf.Lerp(_localZLeftStart, _localZLeftEnd, _elapsedTime / _timeToOpen));

            _rightDoor.transform.position = new Vector3(_rightDoor.transform.position.x, _rightDoor.transform.position.y,
                Mathf.Lerp(_localZRightStart, _localZRightEnd, _elapsedTime / _timeToOpen));

        }
        if (_state == DoorState.Opening && _elapsedTime > _timeToOpen)
        {
            _state = DoorState.Open;
            _elapsedTime = 0f;
        }

        if (_state == DoorState.Closing && _elapsedTime <= _timeToOpen)
        {
            _leftDoor.transform.position = new Vector3(_leftDoor.transform.position.x, _leftDoor.transform.position.y,
                Mathf.Lerp(_localZLeftEnd, _localZLeftStart, _elapsedTime / _timeToOpen));

            _rightDoor.transform.position = new Vector3(_rightDoor.transform.position.x, _rightDoor.transform.position.y,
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
