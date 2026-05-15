using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GameplayUIController : MonoBehaviour
{
    public void RestartLevel()
    {
        DOTween.KillAll();
        SceneManager.LoadScene("Gameplay");
    }

    public void GoToHome()
    {
        DOTween.KillAll();
        SceneData.NextSceneAddress = "HomeScene";
        SceneManager.LoadScene("LoadingScene");
    }

    public void LoadNextLevel()
    {
        DOTween.KillAll();

        //  có 10 level (từ Index 0 đến 9)
        // Nếu màn hiện tại đang là 9 (Level 10), bấm Next sẽ quay về Home
        if (LevelSelectionManager.SelectedLevelIndex >= 9)
        {
            SceneData.NextSceneAddress = "HomeScene";
            SceneManager.LoadScene("LoadingScene");
        }
        else
        {
            // Nếu chưa phải màn cuối thì mới cho tăng màn và nạp tiếp
            LevelSelectionManager.SelectedLevelIndex++;
            SceneManager.LoadScene("Gameplay");
            Debug.Log($"Chuyển sang màn tiếp theo trực tiếp: Index {LevelSelectionManager.SelectedLevelIndex}");
        }
    }
}