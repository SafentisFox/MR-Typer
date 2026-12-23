using UnityEngine;
using UnityEngine.UI;
using Oculus.Interaction;

public class HandleGrabBarVisuals : MonoBehaviour
{
    [SerializeField] private RayInteractable _interactable;
    [SerializeField] private GrabInteractable _interactableGrab;
    [SerializeField] private RectTransform _grabBarTransform;

    private float _baseWidth, _baseHeight, _scaleFactor;

    private void OnEnable()
    {
        if (_interactable != null)
        {
            _interactable.WhenStateChanged += stateChange;
            _interactableGrab.WhenStateChanged += stateChange;
            if (_grabBarTransform != null)
            {
                _scaleFactor = 1f;
                _baseWidth = _grabBarTransform.rect.width;
                _baseHeight = _grabBarTransform.rect.height;
            }
        }
    }

    private void OnDisable()
    {
        if (_interactable != null)
        {
            _interactable.WhenStateChanged -= stateChange;
            _interactableGrab.WhenStateChanged -= stateChange;
            if (_grabBarTransform != null)
            {
                _grabBarTransform.sizeDelta = new Vector2(_baseWidth, _baseHeight);
            }
        }
    }

    private void stateChange(InteractableStateChangeArgs args)
    {
        if (_grabBarTransform == null) return;

        switch (args.NewState)
        {
            case InteractableState.Normal:
                _scaleFactor = 1f;
                break;
            case InteractableState.Hover:
                _scaleFactor = 1.3f;
                break;
            case InteractableState.Select:
                _scaleFactor = 1.1f;
                break;
            default:
                break;
        }
    }

    private void Update()
    {
        if (_grabBarTransform == null) return;

        float width = _grabBarTransform.rect.width;
        float height = _grabBarTransform.rect.height;

        Vector2 newValues = Vector2.Lerp(
            new Vector2(width, height), 
            new Vector2(_baseWidth * _scaleFactor, _baseHeight * _scaleFactor), 
            Time.deltaTime * 12f);

        _grabBarTransform.sizeDelta = newValues;

    }
}
