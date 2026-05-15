using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI; // Thêm namespace này để truy cập component Button
using DG.Tweening;

public class ButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [Header("Settings")]
    [SerializeField] private float _hoverScale = 1.15f; // Tăng con số này lên để hover "đậm" hơn (ví dụ 1.15)
    [SerializeField] private float _pressedScale = 0.9f;
    [SerializeField] private float _duration = 0.15f;

    private Vector3 _originalScale;
    private Button _button; // Khai báo biến để lưu component Button

    void Start()
    {
        _originalScale = transform.localScale;
        _button = GetComponent<Button>(); // Lấy component Button ngay từ đầu
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // NẾU nút đang bị khóa (interactable = false) THÌ không làm gì cả
        if (_button != null && !_button.interactable) return;

        transform.DOKill();
        transform.DOScale(_originalScale * _hoverScale, _duration).SetEase(Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Luôn cho phép chạy Exit để nút thu nhỏ lại nếu lỡ tay khóa nút khi đang hover
        transform.DOKill();
        transform.DOScale(_originalScale, _duration).SetEase(Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_button != null && !_button.interactable) return;

        transform.DOKill();
        transform.DOScale(_originalScale * _pressedScale, 0.1f).SetEase(Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_button != null && !_button.interactable) return;

        transform.DOKill();
        transform.DOScale(_originalScale * _hoverScale, _duration).SetEase(Ease.OutBack);
    }
}