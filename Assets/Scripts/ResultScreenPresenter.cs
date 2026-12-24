using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public sealed class ResultScreenPresenter : MonoBehaviour
{
    [Header("結果頁文字，可留空")]
    [SerializeField] private TMP_Text textTimeValue;
    [SerializeField] private TMP_Text textScoreValue;
    [SerializeField] private TMP_Text textKillValue;
    [SerializeField] private TMP_Text textLevelValue;
    [SerializeField] private TMP_Text textMaxHealthValue;

    [Header("分數設定")]
    [SerializeField, Min(0)] private int pointsPerKill = 1;

    public void ShowResult(float elapsedSeconds, int killCount,
        int? level, float? maxHealth)
    {
        ShowSurvivalTime(elapsedSeconds);
        int safeKills = Mathf.Max(0, killCount);
        long score = (long)safeKills * Mathf.Max(0, pointsPerKill);

        SetText(textScoreValue, score.ToString());
        SetText(textKillValue, safeKills.ToString());
        SetText(textLevelValue, level?.ToString() ?? "-");
        SetText(textMaxHealthValue, maxHealth?.ToString("0.#") ?? "-");
    }

    public void ShowSurvivalTime(float elapsedSeconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(elapsedSeconds));
        SetText(textTimeValue, $"{totalSeconds / 60:00}:{totalSeconds % 60:00}");
    }

    private static void SetText(TMP_Text target, string value)
    {
        if (target != null)
        {
            target.text = value;
        }
    }
}
