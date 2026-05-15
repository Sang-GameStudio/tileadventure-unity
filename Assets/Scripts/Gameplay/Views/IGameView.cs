using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Generic;

public interface IGameView
{
    // Lấy vị trí thế giới của một ô trong khay dựa trên Index
    Vector3 GetRackSlotPosition(int index);

    // Cập nhật điểm số trên UI 
    void UpdateScore(int score);

    // Hiển thị thông báo 
    void ShowWin();
    void ShowLose();

    //  Presenter ra lệnh làm mới trạng thái gạch
    void RefreshBoardExposedStatus(List<TileView> tilesOnBoard);

    void PlaySound(string soundName); // Hàm chung để phát SFX

    // Thêm 2 hàm này
    // Đổi hàm Add để nhận thêm vị trí chèn
    // void AddTileToViewRack(TileView tile, int index);
    // void RemoveTileFromViewRack(TileView tile);
}