using UnityEngine;

public class GameView : MonoBehaviour, IGameView
{
    private GamePresenter _presenter;

    void Start()
    {
        // Khởi tạo MVP
        var model = new GameModel();
        _presenter = new GamePresenter(this, model);
    }

    public void UpdateScore(int score) { /* Cập nhật UI score */ }
    public void ShowWin() { /* Hiện UI thắng */ }
    public void ShowLose() { /* Hiện UI thua */ }
}