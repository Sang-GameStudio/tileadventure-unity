using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Singleton Pattern: Giúp các script khác có thể gọi AudioManager từ bất cứ đâu
    public static AudioManager Instance { get; private set; }

    [Header("Audio Components")]
    [SerializeField] private AudioSource _bgmSource; // Kéo AudioSource phát nhạc vào đây

    [Header("Audio Clips")]
    [SerializeField] private AudioClip _backgroundMusic; // Kéo file nhạc nền (.mp3/.wav) vào đây

    private void Awake()
    {
        // Kiểm tra nếu đã có một AudioManager từ trước rồi
        if (Instance == null)
        {
            Instance = this;

            //  Giữ đối tượng này sống sót qua mọi màn chuyển cảnh!
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Nếu vô tình có cái thứ 2 xuất hiện khi quay lại Home, lập tức hủy nó để tránh trùng nhạc
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Tự động phát nhạc nền ngay khi vào game
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (_bgmSource != null && _backgroundMusic != null && !_bgmSource.isPlaying)
        {
            _bgmSource.clip = _backgroundMusic;
            _bgmSource.loop = true; // Ép nhạc lặp vô hạn
            _bgmSource.Play();
        }
    }

    public void StopBGM()
    {
        if (_bgmSource != null) _bgmSource.Stop();
    }
}