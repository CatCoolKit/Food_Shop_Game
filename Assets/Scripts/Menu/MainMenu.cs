using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject rankPanel;
    [Header("History Display (Optional)")]
    [SerializeField] private RankHistoryUI rankHistoryUI;
    [SerializeField] private BackgroundHistoryPreview backgroundHistoryPreview;

    void Start()
    {
        rankHistoryUI?.Refresh();
        backgroundHistoryPreview?.Refresh();
        ValidateReferences();
    }

    // 1. Chức năng Play: Chuyển sang Scene tiếp theo
    public void PlayGame()
    {
        // Load scene có index là 1 trong Build Settings
        // Hoặc thay bằng tên Scene: SceneManager.LoadScene("GameScene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
       // SceneManager.LoadScene("SampleScene");
    }

    // 2. Chức năng Settings: Mở bảng cài đặt
    public void OpenSettings()
    {
        SetPanelActive(mainMenuPanel, false, nameof(mainMenuPanel));
        SetPanelActive(settingsPanel, true, nameof(settingsPanel));
    }

    // 3. Chức năng Back: Quay lại Menu chính từ Settings
    public void CloseSettings()
    {
        SetPanelActive(mainMenuPanel, true, nameof(mainMenuPanel));
        SetPanelActive(settingsPanel, false, nameof(settingsPanel));
    }

    // 5. Chức năng Rank: Mở bảng xếp hạng Top 10
    public void OpenRank()
    {
        SetPanelActive(mainMenuPanel, false, nameof(mainMenuPanel));
        SetPanelActive(rankPanel, true, nameof(rankPanel));
        rankHistoryUI?.Refresh();
    }

    // 6. Chức năng Back: Quay lại Menu chính từ Rank
    public void CloseRank()
    {
        SetPanelActive(rankPanel, false, nameof(rankPanel));
        SetPanelActive(mainMenuPanel, true, nameof(mainMenuPanel));
    }

    // 4. Chức năng Quit: Thoát game
    public void QuitGame()
    {
        Debug.Log("Game đã thoát!"); // Kiểm tra trong Console khi đang chạy thử
        Application.Quit();
    }

    private void SetPanelActive(GameObject panel, bool isActive, string fieldName)
    {
        if (panel == null)
        {
            Debug.LogWarning($"[MainMenu] Missing reference: {fieldName}. Please assign it in Inspector.", this);
            return;
        }

        panel.SetActive(isActive);
    }

    private void ValidateReferences()
    {
        if (mainMenuPanel == null)
            Debug.LogWarning("[MainMenu] mainMenuPanel is not assigned.", this);
        if (settingsPanel == null)
            Debug.LogWarning("[MainMenu] settingsPanel is not assigned.", this);
        if (rankPanel == null)
            Debug.LogWarning("[MainMenu] rankPanel is not assigned.", this);
    }
}