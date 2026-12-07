using System;
using System.Collections.Generic;
using AirSurfer;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class Player : MonoBehaviour
{
    private const float DefaultForwardSpeed = 10f;
    private const float DefaultClimbSpeed = 10f;
    private const float DefaultHeightRange = 5f;
    private const float DefaultFallDistance = 10f;
    private const float BoardDuration = 0.13f;
    private const int BoardsPerPickup = 3;

    // The names are kept to preserve prefab and scene overrides.
    [SerializeField] private GameObject _boardPref;
    [SerializeField] private Transform _boardParent;
    [SerializeField] private Transform _legPos;
    [SerializeField] private GameManager _gameManager;
    [SerializeField, Min(0.1f)] private float _forwardSpeed = DefaultForwardSpeed;
    [SerializeField, Min(0.1f)] private float _climbSpeed = DefaultClimbSpeed;
    [SerializeField, Min(0.1f)] private float _heightRange = DefaultHeightRange;
    [SerializeField, Min(0.1f)] private float _fallDistance = DefaultFallDistance;

    private readonly List<Board> _boards = new List<Board>();
    private readonly FlightCadence _flight = new FlightCadence(BoardDuration);
    private Rigidbody _body;
    private Board _boardPrefab;
    private Func<bool> _spendBoard;
    private float _spawnHeight;
    private float _gestureHeight;
    private float _wantedHeight;
    private bool _running;

    public int BoardCount => _boards.Count;
    public float ForwardPosition => _body.position.x;
    public event Action<int> BoardCountChanged;

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _body.interpolation = RigidbodyInterpolation.Interpolate;
        _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        _spendBoard = TryDropBoard;
        _spawnHeight = _body.position.y;

        _running = _boardPref != null && _boardPref.TryGetComponent(out _boardPrefab)
            && _boardParent != null && _legPos != null && _gameManager != null;
        if (!_running)
            Debug.LogError("AirSurfer Player requires a board prefab, stack, feet and GameManager.", this);
    }

    public void BeginFlight()
    {
        if (!_running || _flight.IsFlying || !_flight.TryStart(_spendBoard))
            return;

        _gestureHeight = _body.position.y;
        _wantedHeight = _gestureHeight;
        _body.useGravity = false;
    }

    public void EndFlight()
    {
        _flight.Stop();
        if (_body != null && _running)
            _body.useGravity = true;
    }

    public void SetFlightOffset(float offset)
    {
        if (_flight.IsFlying)
            _wantedHeight = Mathf.Clamp(_gestureHeight + offset, _spawnHeight - _heightRange, _spawnHeight + _heightRange);
    }

    public void StopRun()
    {
        _running = false;
        _flight.Stop();
        _body.useGravity = false;
        _body.velocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!_running)
            return;

        if (_body.position.y < _spawnHeight - _fallDistance)
        {
            _gameManager.LoseLevel();
            return;
        }

        bool wasFlying = _flight.IsFlying;
        bool flying = _flight.Advance(Time.fixedDeltaTime, _spendBoard);
        Vector3 velocity = _body.velocity;
        velocity.x = _forwardSpeed;

        if (flying)
            velocity.y = Mathf.Clamp((_wantedHeight - _body.position.y) / Time.fixedDeltaTime, -_climbSpeed, _climbSpeed);
        else if (wasFlying)
        {
            _body.useGravity = true;
            velocity.y = 0f;
        }

        _body.velocity = velocity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_running)
            return;

        if (other.TryGetComponent(out Board board) && board.TryCollect())
        {
            Destroy(board.gameObject);
            CollectBoards();
        }
        else if (other.TryGetComponent(out Barrier _))
            _gameManager.LoseLevel();
        else if (other.TryGetComponent(out Finish _))
            _gameManager.Win();
    }

    private void CollectBoards()
    {
        for (int i = 0; i < BoardsPerPickup; i++)
        {
            Vector3 position = _boards.Count == 0 ? _boardParent.position : _boards[_boards.Count - 1].StackPosition;
            Board board = Instantiate(_boardPrefab, position, _boardParent.rotation, _boardParent);
            board.Store();
            _boards.Add(board);
        }

        BoardCountChanged?.Invoke(BoardCount);
    }

    private bool TryDropBoard()
    {
        if (_boards.Count == 0)
            return false;

        int index = _boards.Count - 1;
        Board board = _boards[index];
        _boards.RemoveAt(index);
        board.Drop(_legPos.position);
        BoardCountChanged?.Invoke(BoardCount);
        return true;
    }

    private void OnDisable()
    {
        EndFlight();
    }
}
