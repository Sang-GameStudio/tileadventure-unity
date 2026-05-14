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

    public void SetTilesOnBoard(List<TileView> tiles)
    {
        _tilesOnBoard = tiles;
    }


    public GamePresenter(IGameView view, GameModel model)
    {
        _view = view;
        _model = model;

        // Đăng ký nhận sự kiện từ Model 
        _model.OnMatchFound += HandleMatchFound;

        // THÊM MỚI: Lắng nghe sự kiện Thắng/Thua
        _model.OnGameWin += () => _view.ShowWin();
        _model.OnGameOver += () => _view.ShowLose();
    }


    // Cập nhật lại hàm này để lấy đúng vị trí trong khay từ Model
    public async void OnTileClicked(TileView tile)
    {
        if (_isProcessingMatch) return;

        // 1. Xóa ô vừa click khỏi danh sách gạch trên bàn
        if (_tilesOnBoard.Contains(tile))
        {
            _tilesOnBoard.Remove(tile);
        }

        // 2. YÊU CẦU LÀM MỚI: Các ô ở dưới sẽ "sáng" lên nếu không còn bị đè
        _view.RefreshBoardExposedStatus(_tilesOnBoard);

        // BƯỚC 1: Đẩy lên lớp cao nhất (1000) để bay xuyên qua tất cả các ô khác mà không bị đè
        tile.SetSortingOrder(1000);

        int targetIndex = CalculateInsertionIndex(tile.TileId);
        Vector3 targetPos = _view.GetRackSlotPosition(targetIndex);

        // BƯỚC 2: Thực hiện bay
        await tile.MoveToAsync(targetPos, FLY_TO_RACK_DURATION);

        // BƯỚC 3: Khi đã chạm khay, đưa về lớp của Khay (100) 
        // Mức 100 vẫn đủ cao để nằm trên toàn bộ bàn chơi (thường chỉ đến 50-60)
        tile.SetSortingOrder(100);

        _activeTilesInRack.Insert(targetIndex, tile);
        _model.AddTileToRack(tile.TileId);

        RearrangeRackVisuals();
    }

    private async void HandleMatchFound(int tileId)
    {
        _isProcessingMatch = true; // Bắt đầu chuỗi animation match

        // Tìm 3 ô cùng loại
        var matches = _activeTilesInRack.FindAll(t => t.TileId == tileId);
        if (matches.Count < 3) return;

        // --- BƯỚC TĂNG UX ---
        // 1. TẠO KHOẢNG NGHỈ (250ms): Để người chơi thấy đủ 3 ô đã tập hợp
        await Task.Delay(MATCH_WAIT_TIME);

        // 2. Chạy animation biến mất đồng thời cho cả 3 ô
        List<Task> animTasks = new List<Task>();
        foreach (var tile in matches)
        {
            animTasks.Add(tile.PlayMatchAnimationAsync());
            _activeTilesInRack.Remove(tile);
        }

        // Đợi cả 3 ô thu nhỏ xong
        await Task.WhenAll(animTasks);

        // 3. SAU KHI BIẾN MẤT: Mới dồn các ô còn lại lấp khoảng trống (Gap-filling)
        RearrangeRackVisuals();

        _isProcessingMatch = false; // Mở khóa cho phép chơi tiếp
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
        // Duyệt qua tất cả các ô hiện có trong khay
        for (int i = 0; i < _activeTilesInRack.Count; i++)
        {
            // Lấy vị trí slot tương ứng từ View
            Vector3 targetPos = _view.GetRackSlotPosition(i);

            // Yêu cầu ô gạch đó bay về vị trí mới (nếu nó chưa ở đó)
            // Dùng DOTween để di chuyển mượt mà
            _activeTilesInRack[i].transform.DOMove(targetPos, REARRANGE_DURATION).SetEase(Ease.OutCubic);
        }
    }




}