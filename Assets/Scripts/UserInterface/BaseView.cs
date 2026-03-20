using UnityEngine;

public abstract class BaseView : MonoBehaviour
{
    [SerializeField] 
    protected CanvasGroup _canvasGroup;

    public virtual void Show()
    {
        gameObject.SetActive(true);

        _canvasGroup.alpha = 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }

    public virtual void Hide()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        gameObject.SetActive(false);
    }
}