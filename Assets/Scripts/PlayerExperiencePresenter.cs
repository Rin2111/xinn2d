using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Slider))]
public sealed class PlayerExperiencePresenter : MonoBehaviour
{
    [SerializeField] private PlayerExperience experience;
    [SerializeField] private TMP_Text experienceText;
    [SerializeField] private TMP_Text levelText; // 可留空

    private Slider experienceSlider;
    private int previousExperience = -1;
    private int previousRequirement = -1;
    private int previousLevel = -1;

    private void Awake()
    {
        experienceSlider = GetComponent<Slider>();
        experienceSlider.minValue = 0f;
        experienceSlider.maxValue = 1f;
        experienceSlider.wholeNumbers = false;
        experienceSlider.interactable = false;
    }

    private void Start()
    {
        if (experience == null && GameManager.Instance != null)
        {
            PlayerUnit player = GameManager.Instance.GetPlayer();
            if (player != null)
                experience = player.GetComponent<PlayerExperience>();
        }

        if (experience == null)
        {
            Debug.LogError("經驗條缺少 PlayerExperience，請指定玩家物件。", this);
            enabled = false;
            return;
        }

        RefreshUI();
    }

    private void LateUpdate()
    {
        // 升級事件先於剩餘 EXP 寫入，因此在數值更新後讀取。
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (experience == null) return;

        int current = experience.CurrentExperience;
        int required = experience.RequiredExperience;
        int level = experience.Level;

        if (current != previousExperience ||
            required != previousRequirement)
        {
            experienceSlider.SetValueWithoutNotify(
                Mathf.Clamp01(experience.ExperienceNormalized));

            if (experienceText != null)
                experienceText.text = $"{current}/{required}";

            previousExperience = current;
            previousRequirement = required;
        }

        if (level != previousLevel)
        {
            if (levelText != null)
                levelText.text = $"Lv.{level}";

            previousLevel = level;
        }
    }
}
