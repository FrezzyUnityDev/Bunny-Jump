using TMPro;
using UnityEngine;

public class LoadingView : MonoBehaviour
{
    [SerializeField] 
    private TMP_Text _loadingText;

    private void Update()
    {
        var time = Mathf.PingPong(Time.time, 1f);
        _loadingText.text = "Loading" + new string('.', Mathf.FloorToInt(time * 3));
    }
}