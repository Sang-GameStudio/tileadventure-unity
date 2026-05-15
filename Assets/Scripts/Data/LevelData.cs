using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TilePosition
{
    public Vector3 position; // Vị trí x, y, z (z dùng để phân lớp layer)
    public int layer;        // Thứ tự lớp (lớp cao hơn sẽ đè lớp thấp hơn)
}

[CreateAssetMenu(fileName = "Level_1", menuName = "Game/LevelData")]
public class LevelData : ScriptableObject
{
    public int levelNumber;
    public int targetTriples; // Số lượng bộ ba cần đạt để thắng (ví dụ: 4)
    public List<TilePosition> tilePositions; // Danh sách các vị trí sẽ đặt ô gạch
}