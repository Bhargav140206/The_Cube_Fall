using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Descent
{
    /// <summary>Score, ability button and pause menu shown during a level.</summary>
    public class Hud : MonoBehaviour
    {
        [SerializeField] Text scoreText;
        [SerializeField] Button abilityButton;
        [SerializeField] Button pauseButton;

        [Header("Pause menu")]
        [SerializeField] GameObject pausePanel;
        [SerializeField] Button resumeButton;
        [SerializeField] Button quitButton;
        [SerializeField] Button restartButton;

        public void Bind(LevelController level)
        {
            abilityButton.gameObject.SetActive(GameData.TriggerMode != AbilityTrigger.DoubleTapOnly);
            abilityButton.onClick.AddListener(level.UseAbility);
            pauseButton.onClick.AddListener(() => SetPaused(true));
            resumeButton.onClick.AddListener(() => SetPaused(false));
            quitButton.onClick.AddListener(() => Leave("MainMenu"));
            restartButton.onClick.AddListener(() => Leave(SceneManager.GetActiveScene().name));
            SetPaused(false);
        }

        public void SetScore(int score)
        {
            scoreText.text = score.ToString();
        }

        void SetPaused(bool paused)
        {
            Time.timeScale = paused ? 0f : 1f;
            AudioListener.pause = paused;
            pausePanel.SetActive(paused);
        }

        void Leave(string scene)
        {
            SetPaused(false);
            SceneManager.LoadScene(scene);
        }
    }
}
