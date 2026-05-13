using UnityEngine;
using System;

public class TileView : MonoBehaviour
{
    [Header("Renderers")]
    [SerializeField] private SpriteRenderer _backgroundRenderer;
    [SerializeField] private SpriteRenderer _iconRenderer;

    [Header("Settings")]
    [SerializeField] private Color _blockedColor = new Color(0.5f, 0.5f, 0.5f, 1f); // Màu tối khi bị chặn
    [SerializeField] private Color _normalColor = Color.white;

    public int TileId { get; private set; }
    public int Layer { get; private set; }
    public bool IsExposed { get; private set; }

    public event Action<TileView> OnTileClicked;

    // Thiết lập dữ liệu ban đầu cho ô gạch
    public void Setup(int id, Sprite icon, int layer)
    {
        TileId = id;
        _iconRenderer.sprite = icon;
        Layer = layer;

        // Cập nhật Sorting Order dựa trên Layer để đảm bảo hiển thị đúng lớp đè lên nhau
        _backgroundRenderer.sortingOrder = layer * 2;
        _iconRenderer.sortingOrder = (layer * 2) + 1;
    }

    // Xử lý logic hiển thị sáng/tối khi bị chặn hoặc lộ ra
    public void SetExposed(bool isExposed)
    {
        IsExposed = isExposed;
        Color targetColor = isExposed ? _normalColor : _blockedColor;

        _backgroundRenderer.color = targetColor;
        _iconRenderer.color = targetColor;
    }

    // Nhận sự kiện click chuột
    private void OnMouseDown()
    {
        if (IsExposed)
        {
            OnTileClicked?.Invoke(this);
        }
    }
}