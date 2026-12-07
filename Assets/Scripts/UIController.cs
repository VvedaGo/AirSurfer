using AirSurfer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _amountBoard;
    [SerializeField] private Slider _levelProgress;
    [SerializeField] private GameObject _loseView;
    [SerializeField] private GameObject _winView;

    public void ResetRun(int initialBoards)
    {
        ShowBoardCount(initialBoards);

        if (_levelProgress != null)
        {
            _levelProgress.interactable = false;
            _levelProgress.minValue = 0f;
            _levelProgress.maxValue = 1f;
            _levelProgress.SetValueWithoutNotify(0f);
        }

        SetPanels(false, false);
    }

    public void ShowBoardCount(int count)
    {
        if (_amountBoard != null)
            _amountBoard.text = count.ToString();
    }

    public void ShowProgress(float progress)
    {
        if (_levelProgress != null)
            _levelProgress.SetValueWithoutNotify(Mathf.Clamp01(progress));
    }

    public void ShowResult(RunOutcome outcome)
    {
        if (outcome == RunOutcome.Won)
            ShowProgress(1f);

        SetPanels(outcome == RunOutcome.Lost, outcome == RunOutcome.Won);
    }

    private void SetPanels(bool lost, bool won)
    {
        if (_loseView != null)
            _loseView.SetActive(lost);
        if (_winView != null)
            _winView.SetActive(won);
    }
}
