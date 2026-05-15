using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có để chuyển cảnh

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        // Nhớ gõ đúng tên Scene bạn đã đặt ở cửa sổ Project nhé
        SceneManager.LoadScene("Gameplay");
    }
}