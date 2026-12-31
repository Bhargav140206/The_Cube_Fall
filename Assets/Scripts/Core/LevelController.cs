using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Descent
{
    /// <summary>One row of a level's difficulty table. Edit these in the Inspector.</summary>
    [Serializable]
    public class DifficultyStage
    {
        [Tooltip("This row is used while the score is at or below this number.")]
        public int maxScore = 15;
        [Tooltip("How fast platforms rise, in units per second.")]
        public float speed = 2.5f;
        [Tooltip("Platform width multiplier. A random value between min and max is used.")]
        public float minWidth = 1f;
        public float maxWidth = 1f;
        [Tooltip("Chance (0 to 1) of special platform A.")]
        [Range(0f, 1f)] public float chanceA = 0.1f;
        [Tooltip("Chance (0 to 1) of special platform B.")]
        [Range(0f, 1f)] public float chanceB = 0.2f;
    }

    /// <summary>
    /// Runs one level: platform spawning, score, abilities, death zones.
    /// All three levels use this script with different values (was level_1.gd, level_2.gd, level_3.gd).
    /// 100 Godot pixels = 1 Unity unit. The 720x1280 Godot screen is x -3.6..3.6 and y 6.4..-6.4 here.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        public static LevelController Instance { get; private set; }

        [Header("Platforms")]
        [SerializeField] Platform defaultPlatform;
        [SerializeField] Platform specialA;
        [SerializeField] Platform specialB;
        [SerializeField] GuideRamp guideRamp;
        [Tooltip("Never spawn special A twice in a row. Used for spikes in level 1.")]
        [SerializeField] bool neverRepeatA;

        [Header("Spawning")]
        [SerializeField] int safePlatforms = 6;
        [SerializeField] float safeWidth = 1.5f;
        [Tooltip("Seconds between the first and second platform.")]
        [SerializeField] float firstDelay = 1.5f;
        [Tooltip("Up and down distance between platforms, in units.")]
        [SerializeField] float platformGap = 4.5f;
        [SerializeField] float spawnY = -7.1f;
        [SerializeField] float firstPlatformY = -1.6f;
        [SerializeField] float spawnHalfWidth = 2.1f;
        [SerializeField] List<DifficultyStage> stages = new List<DifficultyStage>();

        [Header("Death zones")]
        [Tooltip("The player dies when the top of the cube goes above this height.")]
        [SerializeField] float ceilingY = 5.15f;
        [Tooltip("The player dies when the bottom of the cube goes below this height.")]
        [SerializeField] float voidY = -7.17f;

        PlayerController player;
        Hud hud;
        readonly List<Platform> platforms = new List<Platform>();
        int score;
        int cleanStreak;
        int spawnedCount;
        float spawnTimer;
        bool lastWasA;

        public int Score => score;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            player = FindAnyObjectByType<PlayerController>();
            hud = FindAnyObjectByType<Hud>();
            hud.Bind(this);
            hud.SetScore(score);
            player.Input.DoubleTapped += OnDoubleTap;

            SpawnPlatform();
            spawnTimer = firstDelay;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // The order here matters: platforms move first, then the player reacts to them.
        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            spawnTimer -= dt;
            if (spawnTimer <= 0f)
            {
                SpawnPlatform();
                spawnTimer += platformGap / CurrentStage().speed;
            }

            RisingBody.StepAll(dt);
            Physics2D.SyncTransforms();
            player.Step(dt);

            if (!player.IsDead)
            {
                if (player.Top > ceilingY) player.Die(DeathCause.Spike);
                else if (player.Bottom < voidY) player.Die(DeathCause.Void);
            }
        }

        DifficultyStage CurrentStage()
        {
            foreach (DifficultyStage stage in stages)
                if (score <= stage.maxScore) return stage;
            return stages[stages.Count - 1];
        }

        void SpawnPlatform()
        {
            DifficultyStage stage = CurrentStage();
            Platform prefab = defaultPlatform;
            float width = safeWidth;

            if (spawnedCount >= safePlatforms)
            {
                width = Random.Range(stage.minWidth, stage.maxWidth);
                float roll = Random.value;
                if (roll < stage.chanceA)
                {
                    if (!(neverRepeatA && lastWasA)) prefab = specialA;
                }
                else if (roll < stage.chanceA + stage.chanceB)
                {
                    prefab = specialB;
                }
            }
            lastWasA = prefab == specialA;

            Vector2 position = spawnedCount == 0
                ? new Vector2(0f, firstPlatformY)
                : new Vector2(Random.Range(-spawnHalfWidth, spawnHalfWidth), spawnY);

            Platform platform = Spawn(prefab, position, stage.speed);
            // Only the default platform changes width.
            if (prefab == defaultPlatform) platform.SetWidth(width);

            platforms.RemoveAll(p => p == null);
            platforms.Add(platform);
            spawnedCount++;
        }

        Platform Spawn(Platform prefab, Vector2 position, float speed)
        {
            Platform platform = Instantiate(prefab, position, Quaternion.identity, transform);
            platform.riseSpeed = speed;
            return platform;
        }

        // --- Score ---

        /// <summary>Points for landing on a platform. A clean landing builds the streak.</summary>
        public void AddPlatformScore(int points, bool isClean)
        {
            cleanStreak = isClean ? cleanStreak + 1 : 0;

            float multiplier = 1f;
            if (cleanStreak >= 10) multiplier = 2f;
            else if (cleanStreak >= 5) multiplier = 1.5f;

            ChangeScore((int)(points * multiplier));
        }

        /// <summary>Flat points for near misses and escaping bombs. No multiplier.</summary>
        public void AddBonusScore(int points)
        {
            ChangeScore(points);
        }

        void ChangeScore(int amount)
        {
            score += amount;
            hud.SetScore(score);
        }

        // --- Abilities ---

        void OnDoubleTap()
        {
            if (GameData.TriggerMode != AbilityTrigger.ButtonOnly) UseAbility();
        }

        public void UseAbility()
        {
            if (player.IsDead || Time.timeScale == 0f) return;

            switch (GameData.SelectedAbility)
            {
                case Ability.EmergencyPlatform:
                    if (score < 5) return;
                    ChangeScore(-5);
                    Vector2 below = (Vector2)player.transform.position + Vector2.down * 1.5f;
                    Spawn(defaultPlatform, below, CurrentStage().speed).SetWidth(safeWidth);
                    break;

                case Ability.DeadStop:
                    if (score < 4) return;
                    ChangeScore(-4);
                    player.ActivateDeadStop();
                    break;

                case Ability.GuideRamp:
                    if (score < 6) return;
                    Platform target = NearestPlatformBelow();
                    if (target == null) return;
                    ChangeScore(-6);
                    Instantiate(guideRamp, transform).Setup(target, player.transform.position.x);
                    break;
            }
            player.PlayAbilitySound();
        }

        Platform NearestPlatformBelow()
        {
            Platform best = null;
            float bestDistance = float.MaxValue;
            foreach (Platform p in platforms)
            {
                if (p == null) continue;
                float distance = player.transform.position.y - p.transform.position.y;
                if (distance > 0f && distance < bestDistance)
                {
                    bestDistance = distance;
                    best = p;
                }
            }
            return best;
        }

        // --- End of run ---

        public void FinishRun()
        {
            if (score > GameData.HighScore)
            {
                GameData.HighScore = score;
                GameData.Save();
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
