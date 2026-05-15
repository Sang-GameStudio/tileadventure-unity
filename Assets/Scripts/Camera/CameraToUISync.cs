using UnityEngine;

public class CameraToUISync : MonoBehaviour
{
    [Header("Thiết lập Canvas (Giống trong Canvas Scaler)")]
    [SerializeField] private Vector2 _referenceResolution = new Vector2(1920, 1080);

    [Header("Độ lớn Camera mong muốn ở màn hình ngang")]
    [SerializeField] private float _defaultOrthographicSize = 5f;

    private Camera _cam;

    void Start()
    {
        _cam = GetComponent<Camera>();
        AdjustCamera();
    }

    // Dùng LateUpdate để cập nhật ngay lập tức khi Sang đổi kích thước màn hình trong Editor
    void LateUpdate()
    {
        AdjustCamera();
    }

    void AdjustCamera()
    {
        // 1. Tính tỉ lệ màn hình hiện tại và tỉ lệ thiết kế
        float targetAspect = _referenceResolution.x / _referenceResolution.y;
        float currentAspect = (float)Screen.width / Screen.height;

        // 2. Nếu màn hình dọc (hẹp hơn thiết kế), ta phải tăng size Camera để "thu nhỏ" gạch
        if (currentAspect < targetAspect)
        {
            float perspectiveChange = targetAspect / currentAspect;
            _cam.orthographicSize = _defaultOrthographicSize * perspectiveChange;
        }
        else
        {
            // Màn hình ngang thì giữ nguyên size chuẩn
            _cam.orthographicSize = _defaultOrthographicSize;
        }
    }
}