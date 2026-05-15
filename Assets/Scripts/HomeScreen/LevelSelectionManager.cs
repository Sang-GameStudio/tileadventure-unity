using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class LevelSelectionManager : MonoBehaviour
{
    public static int SelectedLevelIndex = 0;

    [Header("UI Settings")]
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _lockedColor = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private Color _selectedColor = Color.yellow;

    [Header("References")]
    [SerializeField] private List<Button> _levelButtons;
    [SerializeField] private Button _playButton;

    private Image _lastSelectedImage;
    private int _tempSelected = -1;

    void Start()
    {
        // Kiểm tra an toàn trước khi điều khiển nút Play
        if (_playButton != null) _playButton.interactable = false;

        SetupLevelButtons();
    }

    private void SetupLevelButtons()
    {
        int maxReached = PlayerPrefs.GetInt("MaxLevelReached", 0);

        for (int i = 0; i < _levelButtons.Count; i++)
        {
            int index = i;
            Button btn = _levelButtons[i];
            if (btn == null) continue;

            bool isUnlocked = i <= maxReached;
            btn.interactable = isUnlocked;

            if (!isUnlocked)
            {
                btn.image.color = _lockedColor;
            }
            else
            {
                // Sử dụng RectTransform của nút để truyền vào hàm SelectLevel
                RectTransform rt = btn.GetComponent<RectTransform>();
                btn.onClick.AddListener(() => SelectLevel(index, rt));
            }
        }
    }

    public void SelectLevel(int levelIndex, RectTransform btnTransform)
    {
        if (btnTransform == null) return;

        _tempSelected = levelIndex;
        if (_playButton != null) _playButton.interactable = true;

        Image currentImage = btnTransform.GetComponent<Image>();

        // 1. Trả lại trạng thái cũ cho nút vừa chọn trước đó
        if (_lastSelectedImage != null && _lastSelectedImage != currentImage)
        {
            _lastSelectedImage.DOKill();
            _lastSelectedImage.DOColor(_normalColor, 0.2f);
            _lastSelectedImage.transform.DOScale(Vector3.one, 0.2f);
        }

        // 2. Highlight nút hiện tại bằng màu sắc và kích thước
        if (currentImage != null)
        {
            currentImage.DOKill();
            currentImage.DOColor(_selectedColor, 0.2f);
            btnTransform.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack);
            _lastSelectedImage = currentImage;
        }

        Debug.Log("Sang đã chọn màn: " + (levelIndex + 1));
    }

    public void OnPlayButtonClick()
    {
        if (_tempSelected != -1)
        {
            SelectedLevelIndex = _tempSelected;

            // 1. Ghi nhớ đích đến là màn chơi game
            SceneData.NextSceneAddress = "Gameplay";

            // 2. Chuyển sang màn Loading (Sử dụng SceneManager thông thường)
            DOTween.KillAll();
            gameObject.SetActive(false);
            UnityEngine.SceneManagement.SceneManager.LoadScene("LoadingScene");
        }
    }

    // Hàm này gắn vào nút "Unlock All" bạn vừa tạo
    public void CheatUnlockAll()
    {
        // Lưu giá trị 10 (hoặc số level tối đa của bạn) vào máy
        PlayerPrefs.SetInt("MaxLevelReached", 10);
        PlayerPrefs.Save();

        // Load lại chính cảnh này để các nút Level tự động sáng lên
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

        Debug.Log("Sang đã kích hoạt chế độ Master Unlock cho HR!");
    }
}