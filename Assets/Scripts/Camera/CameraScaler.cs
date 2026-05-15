using UnityEngine;

public class CameraScaler : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _backgroundRef; // Kéo ảnh nền waterfall vào đây
    [SerializeField] private float _padding = 1.1f; // Khoảng cách lề để không bị sát mép

    void Start() => ScaleCamera();

    public void ScaleCamera()
    {
        if (_backgroundRef == null) return;

        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = _backgroundRef.bounds.size.x / _backgroundRef.bounds.size.y;

        if (screenRatio >= targetRatio)
        {
            // Màn hình ngang (16:9)
            Camera.main.orthographicSize = _backgroundRef.bounds.size.y / 2 * _padding;
        }
        else
        {
            // Màn hình dọc (9:16)
            float differenceInSize = targetRatio / screenRatio;
            Camera.main.orthographicSize = _backgroundRef.bounds.size.y / 2 * differenceInSize * _padding;
        }
    }
}