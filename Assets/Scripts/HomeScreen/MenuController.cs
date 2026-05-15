using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có để chuyển cảnh

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        // Nhớ gõ đúng tên Scene đã đặt ở cửa sổ Project
        SceneManager.LoadScene("Gameplay");
    }
}