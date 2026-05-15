using UnityEngine;

public class DynamicCameraScaler : MonoBehaviour
{
    [Header("Thiết lập vùng chơi")]
    [SerializeField] private float _targetWidth = 10f; // Độ rộng tối thiểu (theo đơn vị Unity) bạn muốn thấy
    [SerializeField] private float _defaultSize = 5f;  // Size mặc định khi ở màn hình ngang

    private Camera _cam;

    void Start()
    {
        _cam = GetComponent<Camera>();
        AdjustCamera();
    }

    // Gọi hàm này trong Update nếu muốn test xoay màn hình liên tục trong Editor
    void LateUpdate()
    {
        AdjustCamera();
    }

    public void AdjustCamera()
    {
        float currentAspect = (float)Screen.width / Screen.height;

        // Tính toán size cần thiết để thấy được _targetWidth
        float requiredSize = _targetWidth / (2 * currentAspect);

        // Chỉ tăng size nếu màn hình hẹp hơn mức cho phép (màn hình dọc)
        _cam.orthographicSize = Mathf.Max(_defaultSize, requiredSize);
    }
}