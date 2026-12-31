using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Descent
{
    /// <summary>World select, play button and options (was main_menu.gd).</summary>
    public class MainMenu : MonoBehaviour
    {
        static readonly string[] AbilityNames =
        {
            "Emergency Platform (Cost: 5)", "Dead Stop (Cost: 4)", "Guide Ramp (Cost: 6)"
        };
        static readonly string[] TriggerNames =
        {
            "Button Only", "Double Tap Only", "Button and Double Tap"
        };

        [Header("Main screen")]
        [SerializeField] Text highScoreText;
        [SerializeField] Button playButton;
        [SerializeField] Button optionsButton;
        [Tooltip("One button per world, in order.")]
        [SerializeField] Button[] worldButtons;
        [Tooltip("Scene to load for each world, in the same order.")]
        [SerializeField] string[] worldScenes;
        [SerializeField] string[] worldNames;

        [Header("Options")]
        [SerializeField] GameObject optionsPanel;
        [SerializeField] Slider volumeSlider;
        [SerializeField] Slider sensitivitySlider;
        [SerializeField] Button abilityButton;
        [SerializeField] Button triggerButton;
        [SerializeField] Button closeButton;

        Text[] worldLabels;
        string[] worldTexts;
        int selectedWorld;

        void Start()
        {
            highScoreText.text = "PERSONAL BEST: " + GameData.HighScore;
            optionsPanel.SetActive(false);

            worldLabels = new Text[worldButtons.Length];
            worldTexts = new string[worldButtons.Length];
            for (int i = 0; i < worldButtons.Length; i++)
            {
                int world = i;
                worldLabels[i] = worldButtons[i].GetComponentInChildren<Text>();
                worldTexts[i] = worldLabels[i].text;
                worldButtons[i].onClick.AddListener(() => SelectWorld(world));
            }

            playButton.onClick.AddListener(() => SceneManager.LoadScene(worldScenes[selectedWorld]));
            optionsButton.onClick.AddListener(() => optionsPanel.SetActive(true));
            closeButton.onClick.AddListener(CloseOptions);

            volumeSlider.value = GameData.Volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
            sensitivitySlider.value = GameData.TouchSensitivity;
            sensitivitySlider.onValueChanged.AddListener(value => GameData.TouchSensitivity = value);
            abilityButton.onClick.AddListener(NextAbility);
            triggerButton.onClick.AddListener(NextTrigger);
            RefreshOptions();
        }

        void SelectWorld(int world)
        {
            selectedWorld = world;
            for (int i = 0; i < worldLabels.Length; i++)
                worldLabels[i].text = i == world ? "PLAY:\n" + worldNames[i] : worldTexts[i];
        }

        void SetVolume(float value)
        {
            GameData.Volume = value;
            GameData.ApplyVolume();
        }

        void NextAbility()
        {
            GameData.SelectedAbility = (Ability)((int)GameData.SelectedAbility % 3 + 1);
            RefreshOptions();
        }

        void NextTrigger()
        {
            GameData.TriggerMode = (AbilityTrigger)(((int)GameData.TriggerMode + 1) % 3);
            RefreshOptions();
        }

        void RefreshOptions()
        {
            abilityButton.GetComponentInChildren<Text>(true).text = AbilityNames[(int)GameData.SelectedAbility - 1];
            triggerButton.GetComponentInChildren<Text>(true).text = TriggerNames[(int)GameData.TriggerMode];
        }

        void CloseOptions()
        {
            optionsPanel.SetActive(false);
            GameData.Save();
        }
    }
}
