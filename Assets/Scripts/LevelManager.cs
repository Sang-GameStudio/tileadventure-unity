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

                tile.SetExposed(true); // <--- THÊM DÒNG NÀY ĐỂ MỞ KHÓA CLICK

                spawnedTiles.Add(tile);
            }
        }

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
        // Dùng Collider để kiểm tra xem hai ô gạch có đè lên nhau không
        return a.GetComponent<Collider2D>().bounds.Intersects(b.GetComponent<Collider2D>().bounds);
    }
}