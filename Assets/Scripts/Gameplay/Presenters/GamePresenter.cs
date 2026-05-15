using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using DG.Tweening; // Cần có reference tới DOTween

public class GamePresenter
{
    // Khai báo các hằng số thời gian ở đây để dễ chỉnh sửa
    private const float FLY_TO_RACK_DURATION = 0.5f; // Tốc độ bay lên khay
    private const float REARRANGE_DURATION = 0.3f;    // Tốc độ dồn chỗ trong khay
    private const int MATCH_WAIT_TIME = 300;     // Thời gian chờ trước khi biến mất

    private readonly IGameView _view;
    private readonly GameModel _model;
    private readonly List<TileView> _activeTilesInRack = new List<TileView>();
    private bool _isProcessingMatch = false; // Khóa tránh click khi đang xử lý match
    private List<TileView> _tilesOnBoard = new List<TileView>(); // Lưu gạch đang ở trên bàn
    private bool _isInserting = false; // Khóa chặn tranh chấp vị trí khi click nhanh

    public void SetTilesOnBoard(List<TileView> tiles)
    {
        _tilesOnBoard = tiles;
    }


    public GamePresenter(IGameView view, GameModel model)
    {
        _view = view;
        _model = model;

        _model.OnMatchFound += HandleMatchFound;

        // Thay vì gọi trực tiếp, gọi qua hàm xử lý có đợi
        _model.OnGameWin += HandleGameWin;
        _model.OnGameOver += HandleGameOver;
    }


    public async void OnTileClicked(TileView tile)
    {
        if (_isProcessingMatch || _isInserting) return;

        _view.PlaySound("tap"); // <--- PHÁT TIẾNG TAP NGAY KHI CLICK

        _isInserting = true;

        // 1. Logic chuẩn bị trên bàn
        if (_tilesOnBoard.Contains(tile)) _tilesOnBoard.Remove(tile);
        _view.RefreshBoardExposedStatus(_tilesOnBoard);
        tile.SetSortingOrder(1000);

        // 2. LOGIC ĐẶT CHỖ (Reservation)
        int targetIndex = CalculateInsertionIndex(tile.TileId);
        _activeTilesInRack.Insert(targetIndex, tile);
        _model.AddTileToRack(tile.TileId);

        _isInserting = false;

        // 3. MỞ KHOẢNG TRỐNG (Crucial Step): 
        // Yêu cầu các ô ĐANG CÓ TRÊN KHAY di chuyển để nhường chỗ, 
        // ngoại trừ viên gạch vừa mới click này.
        RearrangeRackVisuals(tile);

        // 4. BAY VÀO KHOẢNG TRỐNG ĐÃ MỞ
        Vector3 targetPos = _view.GetRackSlotPosition(targetIndex);
        await tile.MoveToAsync(targetPos, FLY_TO_RACK_DURATION);
        tile.SetSortingOrder(100);
    }

    // Thêm tham số skipTile để tránh xung đột animation cho viên gạch đang bay
    private void RearrangeRackVisuals(TileView skipTile = null)
    {
        for (int i = 0; i < _activeTilesInRack.Count; i++)
        {
            TileView currentTile = _activeTilesInRack[i];

            // Nếu là viên gạch đang bay lên thì bỏ qua, không dồn chỗ nó ở đây
            if (currentTile == skipTile) continue;

            Vector3 targetPos = _view.GetRackSlotPosition(i);

            // Dừng animation cũ nếu có để tránh giật lag
            currentTile.transform.DOKill(true);
            currentTile.transform.DOMove(targetPos, REARRANGE_DURATION).SetEase(Ease.OutCubic);
        }
    }


    private async void HandleMatchFound(int tileId)
    {
        // 1. Tìm 3 ô cùng loại (lúc này gạch vẫn còn trong danh sách)
        var matches = _activeTilesInRack.FindAll(t => t.TileId == tileId);
        if (matches.Count < 3) return;

        _isProcessingMatch = true; // Khóa input ngay lập tức
        _view.PlaySound("match"); // <--- PHÁT TIẾNG MATCH KHI ĐỦ BỘ 3

        // 2. Tạm dừng để người chơi thấy đủ 3 ô đã tập hợp trên khay
        await Task.Delay(MATCH_WAIT_TIME);

        // 3. Chạy animation biến mất (await để đợi nó xong)
        List<Task> animTasks = new List<Task>();
        foreach (var tile in matches)
        {
            animTasks.Add(tile.PlayMatchAnimationAsync());

            // Báo cho View xóa gạch này khỏi danh sách bám khay
            // _view.RemoveTileFromViewRack(tile);
        }
        await Task.WhenAll(animTasks);

        // 4. SAU KHI BIẾN MẤT HOÀN TOÀN: Mới xóa khỏi danh sách logic
        foreach (var tile in matches)
        {
            _activeTilesInRack.Remove(tile);
        }

        // 5. Cập nhật lại vị trí các ô còn lại trên khay
        RearrangeRackVisuals();

        _isProcessingMatch = false; // Mở khóa cho phép click tiếp
    }

    private int CalculateInsertionIndex(int tileId)
    {
        // Tìm vị trí cuối cùng của loại tileId trong list hiện tại của Presenter
        int index = _activeTilesInRack.FindLastIndex(t => t.TileId == tileId);

        // Nếu chưa có ô nào cùng loại, trả về vị trí cuối khay (tổng số ô hiện có)
        if (index == -1) return _activeTilesInRack.Count;

        // Nếu đã có, trả về vị trí ngay sau ô cuối cùng đó
        return index + 1;
    }


    private void RearrangeRackVisuals()
    {
        for (int i = 0; i < _activeTilesInRack.Count; i++)
        {
            Vector3 targetPos = _view.GetRackSlotPosition(i);
            // DOKill(true) giúp dừng animation cũ và nhảy thẳng tới đích trước khi chạy animation mới
            _activeTilesInRack[i].transform.DOKill(true);
            _activeTilesInRack[i].transform.DOMove(targetPos, REARRANGE_DURATION).SetEase(Ease.OutCubic);
        }
    }

    private async void HandleGameWin()
    {
        // Đợi cho đến khi không còn gạch nào đang bay hoặc đang diễn animation match
        while (_isProcessingMatch || _isInserting)
        {
            await Task.Delay(100); // Kiểm tra lại mỗi 0.1 giây
        }

        // Phát âm thanh Victory ngay trước khi hiện bảng
        _view.PlaySound("victory");

        // Thêm một khoảng nghỉ ngắn (0.5s) để người chơi kịp "thở" và nhìn khay trống
        await Task.Delay(500);

        _view.ShowWin();
    }

    private async void HandleGameOver()
    {
        // Tương tự cho trường hợp thua, đợi gạch bay vào khay xong mới báo Game Over
        while (_isInserting)
        {
            await Task.Delay(100);
        }

        // Phát âm thanh Thất bại
        _view.PlaySound("fail");

        await Task.Delay(300);
        _view.ShowLose();
    }


}