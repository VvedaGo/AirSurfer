using AirSurfer;
using UnityEngine;

[RequireComponent(typeof(LevelManager))]
public sealed class GameManager : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private UIController _uiController;
    [SerializeField] private Transform _finish;

    private LevelManager _levelManager;
    private CourseProgress _progress;
    private RunOutcome _outcome;
    private bool _navigating;

    private void Awake()
    {
        _levelManager = GetComponent<LevelManager>();
    }

    private void Start()
    {
        if (_player == null || _uiController == null || _finish == null)
        {
            Debug.LogError("AirSurfer GameManager requires a Player, UIController and finish.", this);
            enabled = false;
            return;
        }

        _progress = new CourseProgress(_player.ForwardPosition, _finish.position.x);
        _player.BoardCountChanged += _uiController.ShowBoardCount;
        _uiController.ResetRun(_player.BoardCount);
    }

    private void LateUpdate()
    {
        if (_outcome == RunOutcome.Running && _progress != null)
            _uiController.ShowProgress(_progress.At(_player.ForwardPosition));
    }

    private void OnDestroy()
    {
        if (_player != null && _uiController != null)
            _player.BoardCountChanged -= _uiController.ShowBoardCount;
    }

    // Called by the existing scene buttons.
    public void OpenNextLevel()
    {
        if (!_navigating && _outcome == RunOutcome.Won)
            _navigating = _levelManager.TryOpenNext();
    }

    public void RefreshLevel()
    {
        if (!_navigating)
            _navigating = _levelManager.TryRestart();
    }

    public void LoseLevel() => FinishRun(RunOutcome.Lost);

    public void Win() => FinishRun(RunOutcome.Won);

    private void FinishRun(RunOutcome outcome)
    {
        if (_outcome != RunOutcome.Running || _player == null || _uiController == null)
            return;

        _outcome = outcome;
        _player.StopRun();
        _uiController.ShowResult(outcome);
    }
}
