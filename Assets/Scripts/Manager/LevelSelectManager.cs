using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "Game";

    // Gắn hàm này vào sự kiện OnClick() của các nút trên bản đồ
    // Bấm nút số 1 thì điền tham số là 1, nút số 2 thì điền là 2...
    public void PlayLevel(int levelNumber)
    {
        // Lưu thứ tự màn chơi vào GameManager (Màn 1 tương ứng với vị trí 0 trong danh sách)
        GameManager.SelectedLevelIndex = Mathf.Max(0, levelNumber - 1);

        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }
}