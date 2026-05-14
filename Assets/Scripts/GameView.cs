using UnityEngine;
using System.Collections.Generic;

public class GameView : MonoBehaviour, IGameView
{
    private GamePresenter _presenter;

    [Header("References")]
    [SerializeField] private LevelManager _levelManager;
    [SerializeField] private LevelData _currentLevel; // Kéo Level_1 vào đây

    [Header("Rack Settings")]
    // Kéo 7 cái Empty GameObject đại diện cho 7 slot trong khay vào đây
    [SerializeField] private Transform[] _rackSlots;


    // Đổi thành async void để có thể await việc load level
    async void Start()
    {
        Debug.Log("GameView: Bat dau load level..."); // Thêm dòng này
        var model = new GameModel();

        // Nạp dữ liệu mục tiêu từ ScriptableObject
        if (_currentLevel != null)
        {
            model.TargetTriples = _currentLevel.targetTriples;
        }

        _presenter = new GamePresenter(this, model);

        // Nạp level bất đồng bộ qua Addressables
        if (_levelManager != null && _currentLevel != null)
        {
            var tiles = await _levelManager.LoadLevelAsync(_currentLevel, (tile) => _presenter.OnTileClicked(tile));

            // THÊM DÒNG NÀY: Để Presenter biết trên bàn đang có những ô nào
            _presenter.SetTilesOnBoard(tiles);

            Debug.Log("GameView: Load level xong!"); // Thêm dòng này
        }
        else
        {
            Debug.LogError("GameView: Quen chua keo Manager hoac Level roi Sang oi!");
        }
    }

    // --- Triển khai các thành viên của Interface IGameView ---

    public Vector3 GetRackSlotPosition(int index)
    {
        // Kiểm tra để tránh lỗi tràn mảng nếu index truyền vào sai
        if (index >= 0 && index < _rackSlots.Length)
        {
            return _rackSlots[index].position;
        }
        return Vector3.zero;
    }

    public void UpdateScore(int score)
    {
        Debug.Log($"Score updated: {score}");
        // Sau này sẽ code để cập nhật Text UI ở đây
    }

    public void ShowWin()
    {
        Debug.Log("You Win!"); // [cite: 23, 103]
        // Hiện UI thắng
    }

    public void ShowLose()
    {
        Debug.Log("Game Over!"); // 
        // Hiện UI thua
    }
    // Thêm hàm này vào trong class GameView
    public void RefreshBoardExposedStatus(List<TileView> tilesOnBoard)
    {
        if (_levelManager != null)
        {
            // Gọi Manager để quét lại toàn bộ gạch còn lại trên bàn
            _levelManager.UpdateAllTilesExposedStatus(tilesOnBoard);
        }
    }

}