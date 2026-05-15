using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class AddressableLoader : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider _loadingSlider;
    [SerializeField] private TextMeshProUGUI _percentText;

    // THÊM DÒNG NÀY: Kéo trực tiếp cái Object "Fill" vào đây
    [SerializeField] private Image _fillImage;

    private AsyncOperationHandle<SceneInstance> _handle;

    void Start()
    {
        if (_loadingSlider != null) _loadingSlider.value = 0;
        if (_fillImage != null) _fillImage.fillAmount = 0f; // Reset thanh fill về 0%
        if (_percentText != null) _percentText.text = "0%";

        StartLoading();
    }

    private async void StartLoading()
    {
        float minDuration = 2.0f;
        float startTime = Time.time;

        string targetAddress = SceneData.NextSceneAddress;
        _handle = Addressables.LoadSceneAsync(targetAddress, LoadSceneMode.Single, false);

        float displayProgress = 0;

        while (!_handle.IsDone || displayProgress < 1.0f)
        {
            float actualProgress = _handle.PercentComplete;
            float timeProgress = (Time.time - startTime) / minDuration;

            displayProgress = Mathf.Min(actualProgress, timeProgress);

            // Cập nhật giá trị Slider
            if (_loadingSlider != null) _loadingSlider.value = displayProgress;

            // ĐIỀU KHIỂN ĐỘ LỘ DIỆN CỦA ẢNH (Không làm biến dạng hình)
            if (_fillImage != null) _fillImage.fillAmount = displayProgress;

            if (_percentText != null) _percentText.text = $"{(displayProgress * 100):F0}%";

            if (displayProgress >= 1.0f && _handle.IsDone) break;

            await Task.Yield();
        }

        await Task.Delay(500);

        if (_handle.Status == AsyncOperationStatus.Succeeded)
        {
            _handle.Result.ActivateAsync();
        }
    }
}