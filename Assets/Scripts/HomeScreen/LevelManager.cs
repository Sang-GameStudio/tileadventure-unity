using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; // Sử dụng DOTween cho hiệu ứng

public class LevelManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform _selectionFrame; // Cái viền phát sáng
    [SerializeField] private Button _playButton;

    private int _selectedLevel = -1; // -1 nghĩa là chưa chọn màn nào

    void Start()
    {
        // Ban đầu ẩn nút Play hoặc làm nó mờ đi cho đến khi chọn level
        _playButton.interactable = false;
        _selectionFrame.gameObject.SetActive(false);
    }

    public void SelectLevel(int levelIndex, RectTransform buttonTransform)
    {
        _selectedLevel = levelIndex;
        _playButton.interactable = true;

        // Di chuyển viền phát sáng đến vị trí nút vừa nhấn
        _selectionFrame.gameObject.SetActive(true);
        _selectionFrame.DOKill();

        // Di chuyển và khớp kích thước viền với nút
        _selectionFrame.DOMove(buttonTransform.position, 0.2f);
        _selectionFrame.DOScale(buttonTransform.localScale * 1.1f, 0.2f);

        // Hiệu ứng "nhịp thở" cho cái viền để player chú ý
        _selectionFrame.DOScale(buttonTransform.localScale * 1.15f, 0.5f).SetLoops(-1, LoopType.Yoyo);
    }

    public void OnPlayClick()
    {
        if (_selectedLevel != -1)
        {
            // Lưu level đã chọn vào PlayerPrefs để GameplayScene đọc
            PlayerPrefs.SetInt("CurrentLevel", _selectedLevel);
            UnityEngine.SceneManagement.SceneManager.LoadScene("Gameplay");
        }
    }
}