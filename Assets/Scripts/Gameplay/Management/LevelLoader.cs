// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.AddressableAssets;
// using UnityEngine.ResourceManagement.AsyncOperations;
// using System.Threading.Tasks;
// using UnityEngine.UI;
// using DG.Tweening; // "Phù thủy" chuyển động

// public class HomeLevelSelector : MonoBehaviour
// {
//     [Header("Color Settings")]
//     [SerializeField] private Color _normalColor = Color.white;    // Màu bình thường (Sáng)
//     [SerializeField] private Color _selectedColor = new Color(0.7f, 0.7f, 0.7f); // Màu khi chọn (Đậm hơn)

//     [SerializeField] private Button _playButton;
//     private Image _lastSelectedImage; // Lưu lại Image của nút trước đó

//     private int _currentSelectedLevel = -1;

//     [SerializeField] private TileConfig _tileConfig; // ScriptableObject chứa icon 
//     [SerializeField] private string _tilePrefabAddress = "TilePrefab";


//     void Start()
//     {
//         // Ban đầu chưa chọn màn thì nút Play chưa bấm được
//         if (_playButton != null) _playButton.interactable = false;


//     }

//     // Chỉ để lại 1 tham số levelIndex để hiện lên trong Unity Inspector
//     public void SelectLevel(int levelIndex)
//     {
//         // 1. Tìm cái nút vừa nhấn
//         GameObject clickedButton = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
//         if (clickedButton == null) return;

//         Image currentImage = clickedButton.GetComponent<Image>();

//         // 2. Trả lại màu bình thường cho nút cũ (nếu có)
//         if (_lastSelectedImage != null && _lastSelectedImage != currentImage)
//         {
//             _lastSelectedImage.DOKill();
//             _lastSelectedImage.DOColor(_normalColor, 0.2f); // Trả về màu trắng gốc
//             _lastSelectedImage.transform.DOScale(Vector3.one, 0.2f); // Thu nhỏ lại nếu cần
//         }

//         // 3. Highlight nút hiện tại
//         currentImage.DOKill();
//         currentImage.DOColor(_selectedColor, 0.2f); // Đổi sang màu đậm hơn
//         currentImage.transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack); // Phóng to nhẹ để dễ nhận diện

//         // 4. Lưu lại để xử lý cho lần bấm sau
//         _lastSelectedImage = currentImage;

//         if (_playButton != null) _playButton.interactable = true;
//         Debug.Log("Đã chọn Level: " + levelIndex);


//     }

//     public async Task<List<TileView>> LoadLevelAsync(LevelData levelData, System.Action<TileView> onTileClicked)
//     {
//         List<TileView> spawnedTiles = new List<TileView>();
//         int totalTiles = levelData.tilePositions.Count;

//         // 1. Tạo danh sách icon đảm bảo tính giải được 
//         List<int> solvableIconIds = GenerateSolvableIconIds(totalTiles);

//         // 2. Sinh các ô gạch tại vị trí định sẵn 
//         for (int i = 0; i < totalTiles; i++)
//         {
//             var posData = levelData.tilePositions[i];

//             // Load Prefab bất đồng bộ qua Addressables 
//             AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(_tilePrefabAddress, posData.position, Quaternion.identity);
//             await handle.Task;

//             if (handle.Status == AsyncOperationStatus.Succeeded)
//             {
//                 TileView tile = handle.Result.GetComponent<TileView>();
//                 int iconId = solvableIconIds[i];

//                 // Nạp Sprite tương ứng từ TileConfig
//                 tile.Setup(iconId, _tileConfig.tileIcons[iconId - 1], posData.layer);
//                 tile.OnTileClicked += onTileClicked;

//                 // tile.SetExposed(true); // <--- THÊM DÒNG NÀY ĐỂ MỞ KHÓA CLICK

//                 spawnedTiles.Add(tile);
//             }
//         }

//         //Gọi kiểm tra ngay khi nạp xong tất cả gạch ---
//         Physics2D.SyncTransforms(); // Ép hệ thống cập nhật lại toàn bộ vị trí gạch vừa sinh ra
//         UpdateAllTilesExposedStatus(spawnedTiles);

//         FitCameraToTiles(spawnedTiles);

//         return spawnedTiles;
//     }

//     private List<int> GenerateSolvableIconIds(int totalTiles)
//     {
//         List<int> ids = new List<int>();
//         int numTriples = totalTiles / 3;

//         // 1. Tạo danh sách 14 ID icon và xáo trộn chúng
//         List<int> availableIds = new List<int>();
//         for (int i = 1; i <= 14; i++) availableIds.Add(i);

//         // Shuffle danh sách gốc
//         for (int i = 0; i < availableIds.Count; i++)
//         {
//             int temp = availableIds[i];
//             int randomIndex = UnityEngine.Random.Range(i, availableIds.Count);
//             availableIds[i] = availableIds[randomIndex];
//             availableIds[randomIndex] = temp;
//         }

//         // 2. Lấy numTriples ID khác nhau từ danh sách đã xáo trộn
//         for (int i = 0; i < numTriples; i++)
//         {
//             // Nếu số bộ ba > 14 thì mới bắt đầu bị trùng (hiếm gặp ở các level đầu)
//             int iconId = availableIds[i % 14];
//             for (int j = 0; j < 3; j++) ids.Add(iconId);
//         }

//         // 3. Xáo trộn danh sách cuối cùng để vị trí các ô không bị xếp cạnh nhau ngay lập tức
//         for (int i = 0; i < ids.Count; i++)
//         {
//             int temp = ids[i];
//             int randomIndex = UnityEngine.Random.Range(i, ids.Count);
//             ids[i] = ids[randomIndex];
//             ids[randomIndex] = temp;
//         }
//         return ids;
//     }

//     public void UpdateAllTilesExposedStatus(List<TileView> allTiles)
//     {
//         foreach (var tileA in allTiles)
//         {
//             bool isCovered = false;
//             foreach (var tileB in allTiles)
//             {
//                 // Nếu B ở lớp cao hơn A và vị trí của chúng chồng lấn nhau
//                 if (tileB.Layer > tileA.Layer && IsOverlapping(tileA, tileB))
//                 {
//                     isCovered = true;
//                     break;
//                 }
//             }
//             tileA.SetExposed(!isCovered); // Nếu không bị che thì mới là Exposed
//         }
//     }

//     private bool IsOverlapping(TileView a, TileView b)
//     {
//         Bounds boundsA = a.GetComponent<Collider2D>().bounds;
//         Bounds boundsB = b.GetComponent<Collider2D>().bounds;

//         // --- GIẢI PHÁP 2D THUẦN TÚY ---
//         // Chúng ta chỉ lấy X và Y, bỏ qua Z để tránh lỗi không va chạm trong 3D
//         // Thu nhỏ vùng kiểm tra xuống 0.7f - 0.8f là đẹp nhất cho UX
//         float factor = 0.8f;

//         // Tạo 2 cái Rect (hình chữ nhật 2D) để so sánh
//         Rect rectA = new Rect(
//             boundsA.center.x - (boundsA.size.x * factor) / 2,
//             boundsA.center.y - (boundsA.size.y * factor) / 2,
//             boundsA.size.x * factor,
//             boundsA.size.y * factor
//         );

//         Rect rectB = new Rect(
//             boundsB.center.x - boundsB.size.x / 2,
//             boundsB.center.y - boundsB.size.y / 2,
//             boundsB.size.x,
//             boundsB.size.y
//         );

//         // Dùng Overlaps của Rect để kiểm tra chính xác trên mặt phẳng 2D
//         return rectA.Overlaps(rectB);
//     }

//     // Thêm vào cuối file LevelManager.cs
//     private void OnDrawGizmos()
//     {
//         if (!Application.isPlaying) return;

//         TileView[] tiles = FindObjectsOfType<TileView>();
//         foreach (var tile in tiles)
//         {
//             BoxCollider2D col = tile.GetComponent<BoxCollider2D>();
//             if (col != null)
//             {
//                 // Vẽ đúng vùng lõi 80% mà code đang dùng để check va chạm
//                 float factor = 0.8f;
//                 Gizmos.color = tile.IsExposed ? Color.green : Color.red;

//                 Vector3 size = new Vector3(col.bounds.size.x * factor, col.bounds.size.y * factor, 0.1f);
//                 // Gizmos này sẽ lấy chính xác tâm của Collider (đã có Offset Y)
//                 Gizmos.DrawWireCube(col.bounds.center, size);
//             }
//         }
//     }

//     public void FitCameraToTiles(List<TileView> spawnedTiles)
//     {
//         if (spawnedTiles == null || spawnedTiles.Count == 0) return;

//         // 1. Tạo một cái "hộp" bao quanh viên gạch đầu tiên
//         Bounds bounds = new Bounds(spawnedTiles[0].transform.position, Vector3.zero);

//         // 2. Mở rộng cái hộp đó để chứa hết tất cả các viên gạch còn lại
//         foreach (var tile in spawnedTiles)
//         {
//             bounds.Encapsulate(tile.transform.position);
//         }

//         // 3. Gọi Camera điều chỉnh theo cái hộp này
//         UpdateCameraSize(bounds);
//     }

//     private void UpdateCameraSize(Bounds bounds)
//     {
//         float padding = 1.2f; // Thêm 20% khoảng trống lề để gạch không sát mép màn hình
//         float screenAspect = (float)Screen.width / Screen.height;

//         // Chiều cao cần thiết để thấy hết cái hộp
//         float sizeByHeight = bounds.size.y / 2f;

//         // Chiều cao cần thiết dựa trên chiều rộng của cái hộp (tính theo tỉ lệ màn hình)
//         float sizeByWidth = (bounds.size.x / screenAspect) / 2f;

//         // Chọn cái nào lớn hơn để đảm bảo không bị mất gạch ở bất kỳ chiều nào
//         float finalSize = Mathf.Max(sizeByHeight, sizeByWidth) * padding;

//         // Áp dụng cho Camera với DOTween cho mượt mà
//         Camera.main.transform.DOMove(new Vector3(bounds.center.x, bounds.center.y, -10), 0.5f);
//         DOTween.To(() => Camera.main.orthographicSize, x => Camera.main.orthographicSize = x, finalSize, 0.5f);
//     }
// }


using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Threading.Tasks;
using DG.Tweening; // "Phù thủy" chuyển động

public class LevelLoader : MonoBehaviour
{
    [Header("Configurations")]
    [SerializeField] private TileConfig _tileConfig; // ScriptableObject chứa 14 icon
    [SerializeField] private string _tilePrefabAddress = "TilePrefab"; // Address của gạch trong Addressables

    [Header("Camera Dynamic Adjustments")]
    [Range(1f, 2f)][SerializeField] private float _cameraPadding = 1.35f; // Tăng lề (mặc định cũ là 1.2f)
    [SerializeField] private float _cameraYOffset = 0.8f; // Đẩy camera lên bao nhiêu để kéo gạch xuống dưới

    /// <summary>
    /// Nạp dữ liệu màn chơi bất đồng bộ và trả về danh sách các ô gạch đã sinh ra.
    /// </summary>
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

    /// <summary>
    /// Đảm bảo các bộ 3 icon luôn xuất hiện đủ để có thể hoàn thành màn chơi.
    /// </summary>
    private List<int> GenerateSolvableIconIds(int totalTiles)
    {
        List<int> ids = new List<int>();
        int numTriples = totalTiles / 3;

        List<int> availableIds = new List<int>();
        for (int i = 1; i <= 14; i++) availableIds.Add(i);

        // Shuffle danh sách 14 loại trái cây gốc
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
            for (int j = 0; j < 3; j++) ids.Add(iconId);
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

    /// <summary>
    /// Kiểm tra toàn bộ bàn chơi để xác định ô nào bị đè, ô nào có thể click.
    /// </summary>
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

    // Công cụ debug giúp Sang thấy vùng va chạm trong Editor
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