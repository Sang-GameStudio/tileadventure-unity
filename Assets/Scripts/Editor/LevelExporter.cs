using UnityEngine;
using System.Collections.Generic;
using UnityEditor; // Cần thiết để lưu dữ liệu trong Editor

public class LevelExporter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private LevelData _targetLevelData;
    [SerializeField] private Transform _tilesParent; // Kéo object chứa các ô gạch vào đây

    [ContextMenu("Export Scene to LevelData")]
    public void Export()
    {
        if (_targetLevelData == null || _tilesParent == null)
        {
            Debug.LogError("Vui lòng kéo đầy đủ Target Level Data và Tiles Parent!");
            return;
        }

        // 1. Dọn dẹp dữ liệu cũ trong ScriptableObject
        _targetLevelData.tilePositions = new List<TilePosition>();

        // 2. Tìm tất cả các con của TilesParent
        foreach (Transform child in _tilesParent)
        {
            TileView tileView = child.GetComponent<TileView>();
            if (tileView != null)
            {
                TilePosition newPos = new TilePosition
                {
                    position = child.position,
                    // Lấy con số 0, 1, 2 mà bạn đã nhập tay vào script TileView
                    layer = tileView.Layer
                };
                _targetLevelData.tilePositions.Add(newPos);
            }
        }

        // 3. Đánh dấu để Unity lưu thay đổi vào file Asset
#if UNITY_EDITOR
        EditorUtility.SetDirty(_targetLevelData);
        AssetDatabase.SaveAssets();
#endif

        Debug.Log($"Đã xuất thành công {_targetLevelData.tilePositions.Count} ô vào {_targetLevelData.name}!");
    }
}