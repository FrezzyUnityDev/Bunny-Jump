using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameHudView : MonoBehaviour
{
    [SerializeField] 
    private Button _pauseButton;
    
    [SerializeField] 
    private TMP_Text _scoreText;

    public event Action OnPauseClicked;

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(OnPauseButtonClick);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(OnPauseButtonClick);
    }

    private void OnPauseButtonClick()
    {
        OnPauseClicked?.Invoke();
    }

    public void SetScore(int score)
    {
        _scoreText.text = $"Score: {score}";
    }
}