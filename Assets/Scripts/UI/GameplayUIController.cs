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
        SceneData.NextSceneAddress = "HomeScene"; // Đích đến là Home
        SceneManager.LoadScene("LoadingScene");
    }

    public void LoadNextLevel()
    {
        DOTween.KillAll();
        LevelSelectionManager.SelectedLevelIndex++;
        SceneManager.LoadScene("Gameplay");
    }
}