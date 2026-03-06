using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class EndScreenController : MonoBehaviour
{
    public GameObject panel;

    public TMP_Text redLightText;
    public TMP_Text signalText;
    public TMP_Text speedText;
    public TMP_Text totalText;

    void Start()
    {
        panel.SetActive(false);
    }

    public void ShowResults()
    {
        var v = TrafficViolationManager.Instance;

        redLightText.text = $"Red Light Violations: {v.redLightViolations}";
        signalText.text = $"Turn Signal Violations: {v.turnSignalViolations}";
        speedText.text = $"Speed Violations: {v.speedViolations}";
        totalText.text = $"Total Violations: {v.TotalViolations}";

        panel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // If you pause anywhere else, it should be done there, not required here.
        // (But many people set Time.timeScale = 0 here.)
    }

    public void RestartTest()
    {
        // 1) Unpause
        Time.timeScale = 1f;

        // 2) Clear UI focus (prevents UI from “eating” inputs)
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);

        // 3) Reload scene
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        // Ensure gameplay input feel is back
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}