using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private TileConfig _tileConfig; // ScriptableObject chứa icon 
    [SerializeField] private string _tilePrefabAddress = "TilePrefab";

    public async Task<List<TileView>> LoadLevelAsync(LevelData levelData, System.Action<TileView> onTileClicked)
    {
        List<TileView> spawnedTiles = new List<TileView>();
        int totalTiles = levelData.tilePositions.Count;

        // 1. Tạo danh sách icon đảm bảo tính giải được 
        List<int> solvableIconIds = GenerateSolvableIconIds(totalTiles);

        // 2. Sinh các ô gạch tại vị trí định sẵn 
        for (int i = 0; i < totalTiles; i++)
        {
            var posData = levelData.tilePositions[i];

            // Load Prefab bất đồng bộ qua Addressables 
            AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(_tilePrefabAddress, posData.position, Quaternion.identity);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                TileView tile = handle.Result.GetComponent<TileView>();
                int iconId = solvableIconIds[i];

                // Nạp Sprite tương ứng từ TileConfig
                tile.Setup(iconId, _tileConfig.tileIcons[iconId - 1], posData.layer);
                tile.OnTileClicked += onTileClicked;

                // tile.SetExposed(true); // <--- THÊM DÒNG NÀY ĐỂ MỞ KHÓA CLICK

                spawnedTiles.Add(tile);
            }
        }

        //Gọi kiểm tra ngay khi nạp xong tất cả gạch ---
        Physics2D.SyncTransforms(); // Ép hệ thống cập nhật lại toàn bộ vị trí gạch vừa sinh ra
        UpdateAllTilesExposedStatus(spawnedTiles);

        return spawnedTiles;
    }

    private List<int> GenerateSolvableIconIds(int totalTiles)
    {
        List<int> ids = new List<int>();
        int numTriples = totalTiles / 3;

        // 1. Tạo danh sách 14 ID icon và xáo trộn chúng
        List<int> availableIds = new List<int>();
        for (int i = 1; i <= 14; i++) availableIds.Add(i);

        // Shuffle danh sách gốc
        for (int i = 0; i < availableIds.Count; i++)
        {
            int temp = availableIds[i];
            int randomIndex = UnityEngine.Random.Range(i, availableIds.Count);
            availableIds[i] = availableIds[randomIndex];
            availableIds[randomIndex] = temp;
        }

        // 2. Lấy numTriples ID khác nhau từ danh sách đã xáo trộn
        for (int i = 0; i < numTriples; i++)
        {
            // Nếu số bộ ba > 14 thì mới bắt đầu bị trùng (hiếm gặp ở các level đầu)
            int iconId = availableIds[i % 14];
            for (int j = 0; j < 3; j++) ids.Add(iconId);
        }

        // 3. Xáo trộn danh sách cuối cùng để vị trí các ô không bị xếp cạnh nhau ngay lập tức
        for (int i = 0; i < ids.Count; i++)
        {
            int temp = ids[i];
            int randomIndex = UnityEngine.Random.Range(i, ids.Count);
            ids[i] = ids[randomIndex];
            ids[randomIndex] = temp;
        }
        return ids;
    }

    public void UpdateAllTilesExposedStatus(List<TileView> allTiles)
    {
        foreach (var tileA in allTiles)
        {
            bool isCovered = false;
            foreach (var tileB in allTiles)
            {
                // Nếu B ở lớp cao hơn A và vị trí của chúng chồng lấn nhau
                if (tileB.Layer > tileA.Layer && IsOverlapping(tileA, tileB))
                {
                    isCovered = true;
                    break;
                }
            }
            tileA.SetExposed(!isCovered); // Nếu không bị che thì mới là Exposed
        }
    }

    private bool IsOverlapping(TileView a, TileView b)
    {
        Bounds boundsA = a.GetComponent<Collider2D>().bounds;
        Bounds boundsB = b.GetComponent<Collider2D>().bounds;

        // --- GIẢI PHÁP 2D THUẦN TÚY ---
        // Chúng ta chỉ lấy X và Y, bỏ qua Z để tránh lỗi không va chạm trong 3D
        // Thu nhỏ vùng kiểm tra xuống 0.7f - 0.8f là đẹp nhất cho UX
        float factor = 0.8f;

        // Tạo 2 cái Rect (hình chữ nhật 2D) để so sánh
        Rect rectA = new Rect(
            boundsA.center.x - (boundsA.size.x * factor) / 2,
            boundsA.center.y - (boundsA.size.y * factor) / 2,
            boundsA.size.x * factor,
            boundsA.size.y * factor
        );

        Rect rectB = new Rect(
            boundsB.center.x - boundsB.size.x / 2,
            boundsB.center.y - boundsB.size.y / 2,
            boundsB.size.x,
            boundsB.size.y
        );

        // Dùng Overlaps của Rect để kiểm tra chính xác trên mặt phẳng 2D
        return rectA.Overlaps(rectB);
    }

    // Thêm vào cuối file LevelManager.cs
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        TileView[] tiles = FindObjectsOfType<TileView>();
        foreach (var tile in tiles)
        {
            BoxCollider2D col = tile.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                // Vẽ đúng vùng lõi 80% mà code đang dùng để check va chạm
                float factor = 0.8f;
                Gizmos.color = tile.IsExposed ? Color.green : Color.red;

                Vector3 size = new Vector3(col.bounds.size.x * factor, col.bounds.size.y * factor, 0.1f);
                // Gizmos này sẽ lấy chính xác tâm của Collider (đã có Offset Y)
                Gizmos.DrawWireCube(col.bounds.center, size);
            }
        }
    }
}