using UnityEngine;
using System;
using System.Threading.Tasks;
using UnityEngine.EventSystems;
using DG.Tweening; // Bắt buộc phải có để dùng DOTween

public class TileView : MonoBehaviour, IPointerClickHandler
{
    [Header("Renderers")]
    [SerializeField] private SpriteRenderer _backgroundRenderer;
    [SerializeField] private SpriteRenderer _iconRenderer;

    [Header("Settings")]
    [SerializeField] private Color _blockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private int _layer; // Hiện ô này ra Inspector để bạn nhập số 0, 1, 2...
    public int Layer => _layer; // Các script khác vẫn đọc được giá trị này nhưng không sửa được

    public int TileId { get; private set; }

    public bool IsExposed { get; private set; }

    public event Action<TileView> OnTileClicked;

    // Trong hàm Setup, hãy cập nhật lại logic dùng biến _layer
    public void Setup(int id, Sprite icon, int layer)
    {
        TileId = id;
        _iconRenderer.sprite = icon;
        _layer = layer; // Cập nhật giá trị lớp logic

        // Tự động tính toán thứ tự hiển thị dựa trên lớp logic
        _backgroundRenderer.sortingOrder = _layer * 10;
        _iconRenderer.sortingOrder = (_layer * 10) + 1;
    }

    public void SetExposed(bool isExposed)
    {
        IsExposed = isExposed;
        Color targetColor = isExposed ? _normalColor : _blockedColor;

        _backgroundRenderer.color = targetColor;
        _iconRenderer.color = targetColor;
    }

    // --- Xử lý Animation (Yêu cầu Giai đoạn 2) [cite: 34, 114] ---
    public async Task MoveToAsync(Vector3 targetPosition, float duration)
    {
        // Tắt collider để tránh click trùng khi đang bay
        var collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        // Chờ DOTween hoàn thành bằng async/await [cite: 40, 120]
        await transform.DOMove(targetPosition, duration)
            .SetEase(Ease.OutQuad)
            .AsyncWaitForCompletion();
    }

    // Thay thế hàm PlayMatchAnimation cũ bằng bản Async này
    public async Task PlayMatchAnimationAsync()
    {
        // 1. Hiệu ứng thu nhỏ dần về 0
        await transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.InBack)
            .AsyncWaitForCompletion();

        // 2. Xóa đối tượng sau khi diễn xong
        Destroy(gameObject);
    }

    // --- Xử lý Click (IPointerClickHandler) ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsExposed)
        {
            OnTileClicked?.Invoke(this);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Hàm này chạy ngay khi bạn thay đổi giá trị trong Inspector
        if (_backgroundRenderer != null && _iconRenderer != null)
        {
            _backgroundRenderer.sortingOrder = _layer * 10;
            _iconRenderer.sortingOrder = (_layer * 10) + 1;
        }
    }
#endif

    public void SetSortingOrder(int baseOrder)
    {
        // Giữ nguyên quy tắc: Icon luôn trên Background 1 đơn vị
        _backgroundRenderer.sortingOrder = baseOrder;
        _iconRenderer.sortingOrder = baseOrder + 1;
    }
}