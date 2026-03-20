using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using TMPro;

public class RecordsView : BaseView
{
    [SerializeField] 
    private Button _backButton;
    
    [SerializeField] 
    private TMP_Text _dateText;
    
    [SerializeField] 
    private TMP_Text _scoreText;

    public event Action OnBackClicked;

    private void OnEnable()
    {
        _backButton.onClick.AddListener(OnBackButtonClick);
    }

    private void OnDisable()
    {
        _backButton.onClick.RemoveListener(OnBackButtonClick);
    }

    private void OnBackButtonClick()
    {
        OnBackClicked?.Invoke();
    }

    public void Show(RecordData record)
    {
        base.Show();

        if (record == null || record.Score <= 0)
        {
            _dateText.text = "";
            _scoreText.text = "";
            return;
        }

        _dateText.text = record.Date;
        _scoreText.text = $"Score: {record.Score}";
    }
}