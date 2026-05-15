using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameView : MonoBehaviour, IGameView
{
    private GamePresenter _presenter;

    [Header("Levels")]
    [SerializeField] private List<LevelData> _allLevels; // Kéo 10 màn chơi vào đây
    private int _currentLevelIndex = 0; // Lưu màn hiện tại

    [Header("References")]
    [SerializeField] private LevelLoader _levelManager;
    [SerializeField] private LevelData _currentLevel; // Kéo Level_1 vào đây


    [Header("Rack Settings")]
    // Kéo 7 cái Empty GameObject đại diện cho 7 slot trong khay vào đây
    [SerializeField] private Transform[] _rackSlots;

    [Header("Notification Panels")]
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private GameObject _losePanel;
    [SerializeField] private CanvasGroup _uiCanvasGroup; // Để làm mờ màn hình phía sau nếu muốn
    [SerializeField] private GameObject _nextButton; // <-- THÊM DÒNG NÀY: Kéo nút Next ở bảng Win vào đây

    [Header("In-Game UI to Hide")]
    [SerializeField] private GameObject _mainRack;          // Kéo cái Rack vào đây
    [SerializeField] private GameObject _topRightButtons;   // Kéo Utility_Buttons vào đây

    [Header("Audio Settings")]
    [SerializeField] private AudioSource _sfxSource; // Kéo AudioSource 2 vào đây
    [SerializeField] private AudioClip _tapSound;    // Kéo file 'tap' vào đây
    [SerializeField] private AudioClip _matchSound;  // Kéo file 'match' vào đây
    [SerializeField] private AudioClip _victorySound; // Kéo file SFX Victory (3s) vào đây
    [SerializeField] private AudioClip _failSound;    // Kéo file SFX Failed (2s) vào đây

    // private int _lastWidth;  // Theo dõi chiều rộng màn hình
    // private int _lastHeight; // Theo dõi chiều cao màn hình

    // // Danh sách lưu các viên gạch đang nằm trong khay để di chuyển chúng khi cần
    // private List<TileView> _tilesInRack = new List<TileView>();



    // Đổi thành async void để có thể await việc load level
    async void Start()
    {
        if (_uiCanvasGroup != null)
        {
            _uiCanvasGroup.alpha = 0;
            _uiCanvasGroup.gameObject.SetActive(false);
        }

        // 1. LẤY INDEX TỪ MÀN HOME: 
        // Chúng ta lấy chỉ số màn chơi từ biến tĩnh SelectedLevelIndex
        int index = LevelSelectionManager.SelectedLevelIndex;

        // 2. CẬP NHẬT DỮ LIỆU MÀN CHƠI:
        // Ép biến _currentLevel phải lấy đúng file LevelData trong danh sách All Levels
        if (_allLevels != null && index >= 0 && index < _allLevels.Count)
        {
            _currentLevel = _allLevels[index];
            Debug.Log($"GameView: Dang nạp Level thứ {index + 1}");
        }
        else
        {
            Debug.LogError("Sang ơi, danh sách All Levels trống hoặc Index bị sai rồi!");
        }

        var model = new GameModel();

        // 3. Nạp mục tiêu từ màn chơi đã chọn
        if (_currentLevel != null)
        {
            model.TargetTriples = _currentLevel.targetTriples;
        }

        _presenter = new GamePresenter(this, model);

        // 4. Tiến hành nạp Level
        if (_levelManager != null && _currentLevel != null)
        {
            var tiles = await _levelManager.LoadLevelAsync(_currentLevel, (tile) => _presenter.OnTileClicked(tile));
            _presenter.SetTilesOnBoard(tiles);
        }
    }

    // // Cách đơn giản nhất: Kiểm tra trong Update (chỉ để test)
    // void Update()
    // {
    //     // Nếu độ phân giải màn hình thay đổi so với frame trước
    //     if (Screen.width != _lastWidth || Screen.height != _lastHeight)
    //     {
    //         _lastWidth = Screen.width;
    //         _lastHeight = Screen.height;

    //         // Cập nhật lại vị trí gạch ngay lập tức
    //         RefreshRackPositions();
    //     }
    // }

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
        // 1. Ẩn các thành phần phụ để màn hình thoáng đạt
        _mainRack.SetActive(false);
        _topRightButtons.SetActive(false);

        // --- Tìm và ẩn toàn bộ các ô gạch còn sót lại trên bàn ---
        TileView[] remainingTiles = GameObject.FindObjectsOfType<TileView>();
        foreach (var tile in remainingTiles)
        {
            tile.gameObject.SetActive(false);
        }

        // --- BƯỚC QUAN TRỌNG: LƯU TIẾN TRÌNH ---
        int currentLevel = LevelSelectionManager.SelectedLevelIndex; //
        int maxReached = PlayerPrefs.GetInt("MaxLevelReached", 0); //

        if (currentLevel >= maxReached)
        {
            PlayerPrefs.SetInt("MaxLevelReached", currentLevel + 1); //
            PlayerPrefs.Save();
            Debug.Log("Sang đã mở khóa màn mới: " + (currentLevel + 2));
        }

        // --- THÊM KIỂM TRA MÀN CUỐI ĐỂ ẨN NÚT NEXT ---
        if (_nextButton != null)
        {
            // Nếu chỉ số màn hiện tại bằng với chỉ số cuối cùng của danh sách (index = 9 với 10 level)
            bool isLastLevel = (currentLevel == _allLevels.Count - 1);

            // Nếu là màn cuối thì SetActive(false), ngược lại vẫn hiện bình thường
            _nextButton.SetActive(!isLastLevel);
        }

        // 2. Làm mờ nền mượt mà bằng DOTween
        if (_uiCanvasGroup != null)
        {
            _uiCanvasGroup.gameObject.SetActive(true);
            _uiCanvasGroup.alpha = 0;
            _uiCanvasGroup.DOFade(1f, 0.4f);
        }

        // 3. Hiện bảng Victory với hiệu ứng nảy
        _winPanel.SetActive(true);
        _winPanel.transform.localScale = Vector3.zero;
        _winPanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
    }
    public void ShowLose()
    {
        // Tương tự cho bảng thua
        _mainRack.SetActive(false);
        _topRightButtons.SetActive(false);

        // --- THÊM DÒNG NÀY: Tìm và ẩn toàn bộ các ô gạch còn sót lại trên bàn ---
        TileView[] remainingTiles = GameObject.FindObjectsOfType<TileView>();
        foreach (var tile in remainingTiles)
        {
            tile.gameObject.SetActive(false);
        }

        // 2. Làm mờ nền mượt mà bằng DOTween
        if (_uiCanvasGroup != null)
        {
            _uiCanvasGroup.gameObject.SetActive(true);
            _uiCanvasGroup.alpha = 0;
            _uiCanvasGroup.DOFade(1f, 0.4f);
        }

        _losePanel.SetActive(true);
        _losePanel.transform.localScale = Vector3.zero;
        _losePanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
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

    public void PlaySound(string soundName)
    {
        // Reset pitch về 1 cho âm thanh hệ thống để nghe cho chuẩn
        _sfxSource.pitch = 1f;

        switch (soundName)
        {
            case "tap":
                _sfxSource.pitch = Random.Range(0.9f, 1.1f);
                _sfxSource.PlayOneShot(_tapSound);
                break;
            case "match":
                _sfxSource.PlayOneShot(_matchSound);
                break;
            case "victory": // THÊM MỚI
                _sfxSource.PlayOneShot(_victorySound);
                break;
            case "fail":    // THÊM MỚI
                _sfxSource.PlayOneShot(_failSound);
                break;
        }
    }

    // public void RefreshRackPositions()
    // {
    //     if (_tilesInRack == null || _tilesInRack.Count == 0) return;

    //     // Ép Canvas cập nhật lại toàn bộ vị trí các UI Element ngay lập tức
    //     Canvas.ForceUpdateCanvases();

    //     for (int i = 0; i < _tilesInRack.Count; i++)
    //     {
    //         if (_tilesInRack[i] != null && i < _rackSlots.Length)
    //         {
    //             Vector3 targetPos = _rackSlots[i].position;

    //             // Dừng mọi hành động cũ và bay về vị trí mới
    //             _tilesInRack[i].transform.DOKill();
    //             _tilesInRack[i].transform.DOMove(targetPos, 0.25f).SetEase(Ease.OutCubic);
    //         }
    //     }
    // }

    // Thêm vào trong class GameView
    // public void AddTileToViewRack(TileView tile, int index)
    // {
    //     if (!_tilesInRack.Contains(tile))
    //     {
    //         // Chèn đúng vào vị trí mà Presenter đã tính toán
    //         _tilesInRack.Insert(index, tile);
    //     }
    // }

    // public void RemoveTileFromViewRack(TileView tile)
    // {
    //     if (_tilesInRack.Contains(tile))
    //     {
    //         _tilesInRack.Remove(tile);
    //     }
    // }


}