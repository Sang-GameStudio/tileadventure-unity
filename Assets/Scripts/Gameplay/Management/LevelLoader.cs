using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;
using DG.Tweening;

public class LevelLoader : MonoBehaviour
{
    [Header("Configurations")]
    [SerializeField] private TileConfig _tileConfig; // ScriptableObject chứa 14 icon
    [SerializeField] private string _tilePrefabAddress = "TilePrefab"; // Address của gạch trong Addressables

    [Header("Camera Dynamic Adjustments")]
    [Range(1f, 2f)][SerializeField] private float _cameraPadding = 1.35f; // Tăng lề (mặc định cũ là 1.2f)
    [SerializeField] private float _cameraYOffset = 0.8f; // Đẩy camera lên bao nhiêu để kéo gạch xuống dưới


    // Nạp dữ liệu màn chơi bất đồng bộ và trả về danh sách các ô gạch đã sinh ra.

    public async Task<List<TileView>> LoadLevelAsync(LevelData levelData, System.Action<TileView> onTileClicked)
    {
        List<TileView> spawnedTiles = new List<TileView>();
        int totalTiles = levelData.tilePositions.Count;

        // 1. Tạo danh sách icon đảm bảo tính giải được (chia hết cho 3)
        List<int> solvableIconIds = GenerateSolvableIconIds(totalTiles);

        // 2. Sinh các ô gạch tại vị trí định sẵn từ ScriptableObject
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

                // Thiết lập ID, Sprite và Layer hiển thị
                tile.Setup(iconId, _tileConfig.tileIcons[iconId - 1], posData.layer);
                tile.OnTileClicked += onTileClicked;

                spawnedTiles.Add(tile);
            }
        }

        // 3. Ép hệ thống vật lý cập nhật để kiểm tra chồng lấn chính xác
        Physics2D.SyncTransforms();
        UpdateAllTilesExposedStatus(spawnedTiles);

        // 4. Tự động điều chỉnh Camera để thấy toàn bộ màn chơi
        FitCameraToTiles(spawnedTiles);

        return spawnedTiles;
    }


    // Đảm bảo các bộ 3 icon luôn xuất hiện đủ để có thể hoàn thành màn chơi.
    private List<int> GenerateSolvableIconIds(int totalTiles)
    {
        List<int> ids = new List<int>();
        int numTriples = totalTiles / 3;

        List<int> availableIds = new List<int>();
        for (int i = 1; i <= 14; i++) availableIds.Add(i);

        // trộn danh sách 14 loại trái cây gốc
        for (int i = 0; i < availableIds.Count; i++)
        {
            int temp = availableIds[i];
            int randomIndex = UnityEngine.Random.Range(i, availableIds.Count);
            availableIds[i] = availableIds[randomIndex];
            availableIds[randomIndex] = temp;
        }

        // Lấy các bộ 3 từ danh sách đã xáo trộn
        for (int i = 0; i < numTriples; i++)
        {
            int iconId = availableIds[i % 14];
            for (int j = 0; j < 3; j++) ids.Add(iconId); // thêm 3 lần loại iconId vào danh sách ids
        }

        // Xáo trộn lần cuối để các ô gạch không nằm cạnh nhau quá dễ dàng
        for (int i = 0; i < ids.Count; i++)
        {
            int temp = ids[i];
            int randomIndex = UnityEngine.Random.Range(i, ids.Count);
            ids[i] = ids[randomIndex];
            ids[randomIndex] = temp;
        }
        return ids;
    }


    // Kiểm tra toàn bộ bàn chơi để xác định ô nào bị đè, ô nào có thể click.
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
            tileA.SetExposed(!isCovered);
        }
    }

    private bool IsOverlapping(TileView a, TileView b)
    {
        Bounds boundsA = a.GetComponent<Collider2D>().bounds;
        Bounds boundsB = b.GetComponent<Collider2D>().bounds;

        // Dùng vùng lõi 80% để kiểm tra va chạm 2D thuần túy
        float factor = 0.8f;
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

        return rectA.Overlaps(rectB);
    }

    public void FitCameraToTiles(List<TileView> spawnedTiles)
    {
        if (spawnedTiles == null || spawnedTiles.Count == 0) return;

        Bounds bounds = new Bounds(spawnedTiles[0].transform.position, Vector3.zero);
        foreach (var tile in spawnedTiles)
        {
            bounds.Encapsulate(tile.transform.position);
        }

        UpdateCameraSize(bounds);
    }

    private void UpdateCameraSize(Bounds bounds)
    {
        float screenAspect = (float)Screen.width / Screen.height;

        // Chiều cao cần thiết dựa trên cụm gạch
        float sizeByHeight = bounds.size.y / 2f;
        float sizeByWidth = (bounds.size.x / screenAspect) / 2f;

        // 1. Tính toán Orthographic Size mới dựa trên khoảng lề rộng hơn (_cameraPadding)
        float finalSize = Mathf.Max(sizeByHeight, sizeByWidth) * _cameraPadding;

        // 2. TÍNH TÂM CAMERA MỚI: Đẩy Y của camera lên một chút (_cameraYOffset)
        // Khi góc nhìn camera dịch lên trên, các vật thể trong thế giới (gạch) sẽ tự động hạ thấp xuống trên màn hình game!
        Vector3 targetCameraPos = new Vector3(bounds.center.x, bounds.center.y + _cameraYOffset, -10);

        // 3. Thực hiện di chuyển và zoom mượt mà bằng DOTween
        Camera.main.transform.DOKill();
        Camera.main.transform.DOMove(targetCameraPos, 0.5f);
        DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, finalSize, 0.5f);

    }

    // Công cụ debug giúp thấy vùng va chạm trong Editor
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        TileView[] tiles = FindObjectsOfType<TileView>();
        foreach (var tile in tiles)
        {
            BoxCollider2D col = tile.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                float factor = 0.8f;
                Gizmos.color = tile.IsExposed ? Color.green : Color.red;
                Vector3 size = new Vector3(col.bounds.size.x * factor, col.bounds.size.y * factor, 0.1f);
                Gizmos.DrawWireCube(col.bounds.center, size);
            }
        }
    }
}