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

    public int TileId { get; private set; }
    public int Layer { get; private set; }
    public bool IsExposed { get; private set; }

    public event Action<TileView> OnTileClicked;

    // --- Khởi tạo dữ liệu ---
    public void Setup(int id, Sprite icon, int layer)
    {
        TileId = id;
        _iconRenderer.sprite = icon;
        Layer = layer;

        // Sắp xếp thứ tự hiển thị dựa trên layer [cite: 18, 98]
        _backgroundRenderer.sortingOrder = layer * 2;
        _iconRenderer.sortingOrder = (layer * 2) + 1;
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

    public void PlayMatchAnimation()
    {
        // Hiệu ứng thu nhỏ khi biến mất [cite: 33, 113]
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack).OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    // --- Xử lý Click (IPointerClickHandler) ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsExposed)
        {
            OnTileClicked?.Invoke(this);
        }
    }
}