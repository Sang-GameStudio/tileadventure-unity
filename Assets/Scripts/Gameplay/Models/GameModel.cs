using System;
using System.Collections.Generic;
using System.Linq;

public class GameModel
{
    // Danh sách ID các loại icon hiện có trong khay (ví dụ: 1, 1, 2, 5...)
    private List<int> _tilesInRack = new List<int>();

    // Các hằng số cấu hình theo đề bài
    public const int MaxRackSlots = 7;
    public const int MatchCount = 3;

    public int TotalTriplesMatched { get; private set; }
    public int TargetTriples { get; set; }

    // Sự kiện thông báo khi dữ liệu thay đổi để Presenter cập nhật View
    public Action<List<int>, int> OnRackUpdated; // Gửi danh sách mới và vị trí vừa chèn
    public Action<int> OnMatchFound;             // Gửi ID của loại vừa match
    public Action OnGameOver;
    public Action OnGameWin;

    public void AddTileToRack(int tileId)
    {
        if (_tilesInRack.Count >= MaxRackSlots) return;

        // 1. Tìm vị trí chèn: Ô mới phải nằm cạnh các ô cùng loại đã có 
        int insertionIndex = _tilesInRack.LastIndexOf(tileId);
        if (insertionIndex == -1)
        {
            _tilesInRack.Add(tileId);
            insertionIndex = _tilesInRack.Count - 1;
        }
        else
        {
            insertionIndex++;
            _tilesInRack.Insert(insertionIndex, tileId);
        }

        OnRackUpdated?.Invoke(new List<int>(_tilesInRack), insertionIndex);

        // 2. Kiểm tra Match 3 
        CheckForMatch(tileId);
    }

    private void CheckForMatch(int tileId)
    {
        // Đếm số lượng ô cùng loại trong khay
        int count = _tilesInRack.Count(t => t == tileId);

        if (count >= MatchCount)
        {
            // Xóa 3 ô khỏi danh sách dữ liệu
            for (int i = 0; i < MatchCount; i++)
            {
                _tilesInRack.Remove(tileId);
            }

            TotalTriplesMatched++;
            OnMatchFound?.Invoke(tileId);
            OnRackUpdated?.Invoke(new List<int>(_tilesInRack), -1);

            // Kiểm tra điều kiện thắng [cite: 23, 103]
            if (TotalTriplesMatched >= TargetTriples)
            {
                OnGameWin?.Invoke();
                return;
            }
        }

        // Kiểm tra điều kiện thua: Khay đầy và không có match [cite: 24, 104]
        if (_tilesInRack.Count >= MaxRackSlots)
        {
            OnGameOver?.Invoke();
        }
    }
}