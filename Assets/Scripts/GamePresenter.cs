using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using DG.Tweening; // Cần có reference tới DOTween

public class GamePresenter
{
    private readonly IGameView _view;
    private readonly GameModel _model;
    private readonly List<TileView> _activeTilesInRack = new List<TileView>();

    public GamePresenter(IGameView view, GameModel model)
    {
        _view = view;
        _model = model;

        // Đăng ký nhận sự kiện từ Model 
        _model.OnMatchFound += HandleMatchFound;
    }

    public async void OnTileClicked(TileView tile)
    {
        // 1. Hỏi Model xem Tile này sẽ nằm ở vị trí nào trong khay
        // (Chúng ta sẽ tạm gọi logic này, thực tế Model đã xử lý list ID)
        int targetIndex = CalculateInsertionIndex(tile.TileId);

        // 2. Lấy tọa độ đích từ View
        Vector3 targetPos = _view.GetRackSlotPosition(targetIndex);

        // 3. Chạy animation bay và ĐỢI nó hoàn thành 
        await tile.MoveToAsync(targetPos, 0.4f);

        // 4. Sau khi bay xong mới báo cho Model cập nhật logic [cite: 20, 100]
        _model.AddTileToRack(tile.TileId);

        // Lưu tham chiếu TileView để xóa nếu có Match
        _activeTilesInRack.Insert(targetIndex, tile);

        // Sắp xếp lại vị trí các Tile khác trong khay (nếu cần)
        RearrangeRackVisuals();
    }

    private void HandleMatchFound(int tileId)
    {
        // Tìm và chạy animation xóa 3 ô cùng loại [cite: 22, 102, 29, 109]
        var matches = _activeTilesInRack.FindAll(t => t.TileId == tileId);
        foreach (var tile in matches)
        {
            tile.PlayMatchAnimation();
            _activeTilesInRack.Remove(tile);
        }
    }

    private int CalculateInsertionIndex(int tileId)
    {
        // Logic tìm vị trí chèn tương tự như trong Model để View bay đúng chỗ
        return 0; // Tạm thời trả về 0 để test
    }


    private void RearrangeRackVisuals()
    {
        // Duyệt qua tất cả các ô hiện có trong khay
        for (int i = 0; i < _activeTilesInRack.Count; i++)
        {
            // Lấy vị trí slot tương ứng từ View
            Vector3 targetPos = _view.GetRackSlotPosition(i);

            // Yêu cầu ô gạch đó bay về vị trí mới (nếu nó chưa ở đó)
            // Dùng DOTween để di chuyển mượt mà
            _activeTilesInRack[i].transform.DOMove(targetPos, 0.2f).SetEase(Ease.OutCubic);
        }
    }
}