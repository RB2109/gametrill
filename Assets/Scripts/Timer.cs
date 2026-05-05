// Timer.cs
// Attach to ANY GameObject in your scene.
// No singleton, no DontDestroyOnLoad needed.
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [Header("UI — assign in Inspector")]
    public TextMeshProUGUI currentTimeText;
    public TextMeshProUGUI bestTimeText;

    private float elapsed = 0f;
    private bool running = true; // starts automatically on scene load
    private string BestTimeKey => "BestTime_" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

    void Start()
    {
        // Show best time immediately on load
        UpdateBestTimeUI();
    }

    void Update()
    {
        if (!running) return;
        elapsed += Time.deltaTime;
        if (currentTimeText != null)
            currentTimeText.text = FormatTime(elapsed);
    }

    // Call this when the player finishes / dies
    public void StopTimer()
    {
        running = false;
        TrySaveBestTime();
        UpdateBestTimeUI();
    }

    public void ResetTimer()
    {
        elapsed = 0f;
        running = true;
    }

    public float GetElapsed() => elapsed;

    private void TrySaveBestTime()
    {
        float best = PlayerPrefs.GetFloat(BestTimeKey, -1f);
        if (best < 0f || elapsed < best)
        {
            PlayerPrefs.SetFloat(BestTimeKey, elapsed);
            PlayerPrefs.Save();
        }
    }

    private void UpdateBestTimeUI()
    {
        if (bestTimeText == null) return;
        float best = PlayerPrefs.GetFloat(BestTimeKey, -1f);
        bestTimeText.text = best < 0f
            ? "Best: --:--:---"
            : "Best: " + FormatTime(best);
    }

    private string FormatTime(float t)
    {
        int min  = (int)(t / 60f);
        int sec  = (int)(t % 60f);
        int ms   = (int)((t - Mathf.Floor(t)) * 1000f);
        return string.Format("{0:00}:{1:00}:{2:000}", min, sec, ms);
    }
}