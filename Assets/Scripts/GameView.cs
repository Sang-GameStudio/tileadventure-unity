using UnityEngine;
using System.Collections.Generic;

public class GameView : MonoBehaviour, IGameView
{
    private GamePresenter _presenter;

    [Header("Rack Settings")]
    // Kéo 7 cái Empty GameObject đại diện cho 7 slot trong khay vào đây
    [SerializeField] private Transform[] _rackSlots;

    void Start()
    {
        // Khởi tạo MVP
        var model = new GameModel();
        // Giả sử lấy số bộ ba mục tiêu từ LevelData đầu tiên để test
        model.TargetTriples = 4; // [cite: 23, 103]

        _presenter = new GamePresenter(this, model);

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
}