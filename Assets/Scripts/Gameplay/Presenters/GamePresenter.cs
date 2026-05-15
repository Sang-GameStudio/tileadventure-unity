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

        // Thay vì gọi trực tiếp, chúng ta gọi qua hàm xử lý có đợi
        _model.OnGameWin += HandleGameWin;
        _model.OnGameOver += HandleGameOver;
    }


    // // Cập nhật lại hàm này để lấy đúng vị trí trong khay từ Model
    // public async void OnTileClicked(TileView tile)
    // {
    //     if (_isProcessingMatch) return;

    //     _isInserting = true; // Bắt đầu "đặt chỗ"

    //     // 1. Xóa ô vừa click khỏi danh sách gạch trên bàn
    //     if (_tilesOnBoard.Contains(tile))
    //     {
    //         _tilesOnBoard.Remove(tile);
    //     }

    //     // 2. YÊU CẦU LÀM MỚI: Các ô ở dưới sẽ "sáng" lên nếu không còn bị đè
    //     _view.RefreshBoardExposedStatus(_tilesOnBoard);

    //     // BƯỚC 1: Đẩy lên lớp cao nhất (1000) để bay xuyên qua tất cả các ô khác mà không bị đè
    //     tile.SetSortingOrder(1000);

    //     int targetIndex = CalculateInsertionIndex(tile.TileId);
    //     Vector3 targetPos = _view.GetRackSlotPosition(targetIndex);

    //     // BƯỚC 2: Thực hiện bay
    //     await tile.MoveToAsync(targetPos, FLY_TO_RACK_DURATION);

    //     // BƯỚC 3: Khi đã chạm khay, đưa về lớp của Khay (100) 
    //     // Mức 100 vẫn đủ cao để nằm trên toàn bộ bàn chơi (thường chỉ đến 50-60)
    //     tile.SetSortingOrder(100);

    //     _activeTilesInRack.Insert(targetIndex, tile);
    //     _model.AddTileToRack(tile.TileId);

    //     RearrangeRackVisuals();
    // }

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

        // THÊM DÒNG NÀY: Báo cho View biết có gạch mới vào khay
        // _view.AddTileToViewRack(tile, targetIndex);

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
    // private async void HandleMatchFound(int tileId)
    // {
    //     _isProcessingMatch = true; // Bắt đầu chuỗi animation match

    //     // Tìm 3 ô cùng loại
    //     var matches = _activeTilesInRack.FindAll(t => t.TileId == tileId);
    //     if (matches.Count < 3) return;

    //     // --- BƯỚC TĂNG UX ---
    //     // 1. TẠO KHOẢNG NGHỈ (250ms): Để người chơi thấy đủ 3 ô đã tập hợp
    //     await Task.Delay(MATCH_WAIT_TIME);

    //     // 2. Chạy animation biến mất đồng thời cho cả 3 ô
    //     List<Task> animTasks = new List<Task>();
    //     foreach (var tile in matches)
    //     {
    //         animTasks.Add(tile.PlayMatchAnimationAsync());
    //         _activeTilesInRack.Remove(tile);
    //     }

    //     // Đợi cả 3 ô thu nhỏ xong
    //     await Task.WhenAll(animTasks);

    //     // 3. SAU KHI BIẾN MẤT: Mới dồn các ô còn lại lấp khoảng trống (Gap-filling)
    //     RearrangeRackVisuals();

    //     _isProcessingMatch = false; // Mở khóa cho phép chơi tiếp
    // }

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


    // private void RearrangeRackVisuals()
    // {
    //     // Duyệt qua tất cả các ô hiện có trong khay
    //     for (int i = 0; i < _activeTilesInRack.Count; i++)
    //     {
    //         // Lấy vị trí slot tương ứng từ View
    //         Vector3 targetPos = _view.GetRackSlotPosition(i);

    //         // Yêu cầu ô gạch đó bay về vị trí mới (nếu nó chưa ở đó)
    //         // Dùng DOTween để di chuyển mượt mà
    //         _activeTilesInRack[i].transform.DOMove(targetPos, REARRANGE_DURATION).SetEase(Ease.OutCubic);
    //     }
    // }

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