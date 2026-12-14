using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        [Header("Enemies In This Wave")]
        public GameObject[] enemies;

        [Header("Spawn Settings")]
        public float timeBetweenEnemies = 1f;
    }

    [System.Serializable]
    public class BossWave
    {
        public int waveNumber;
        public GameObject healthBarObject;
        public Image healthBarFill;

        [Header("Boss Dialogue")]
        public GameObject dialoguePanel;
        public float dialogueDuration = 2f;
    }

    [Header("Waves")]
    public Wave[] waves;

    [Header("Wave Settings")]
    public float timeBetweenWaves = 100f;

    [Header("Spawn Point")]
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;

    [Header("UI Elements")]
    public Image clock;
    public TextMeshProUGUI wavecounter;
    public GameObject waveGrayedOut;
    public GameObject waveButton;

    [Header("Boss Waves")]
    public BossWave[] bossWaves;

    [Header("Object To Disable")]
    [SerializeField] private GameObject objectToDisable;

    [Header("Orc Tutorial")]
    public GameObject panel;
    public int waveToShowPanel = 2;
    public NewCameraMovement camera;
    public GameObject gameUI;
    public GameObject tutorialButton;
    public static float clocktime;

    private float maxClockTime;
    private int currentWave = 0;
    private bool clockrunout = false;
    private bool clockticking = false;
    private int wavenumber = 0;
    private int maxwaves;

    private EnemyHealth activeBoss;
    private BossWave activeBossWave;
    private Coroutine bossDialogueCoroutine;

    void Start()
    {
        maxwaves = waves.Length;
        clocktime = timeBetweenWaves;
        maxClockTime = timeBetweenWaves;

        // Hide all boss health bars and dialogue panels.
        foreach (BossWave bossWave in bossWaves)
        {
            if (bossWave.healthBarObject != null)
                bossWave.healthBarObject.SetActive(false);

            if (bossWave.dialoguePanel != null)
                bossWave.dialoguePanel.SetActive(false);
        }

        waveButton.SetActive(true);

        StartCoroutine(StartWaves());
    }

    IEnumerator StartWaves()
    {
        if (objectToDisable != null)
        {
            objectToDisable.SetActive(false);
        }

        while (currentWave < waves.Length)
        {
            waveGrayedOut.SetActive(false);

            if (currentWave != 0)
            {
                clockticking = true;

                yield return new WaitUntil(() => clockrunout);

                clockticking = false;
            }

            yield return StartCoroutine(
                SpawnWave(waves[currentWave])
            );

            currentWave++;
            wavenumber++;
        }
    }

    IEnumerator SpawnWave(Wave wave)
    {
        waveGrayedOut.SetActive(true);

        foreach (GameObject enemy in wave.enemies)
        {
            if (enemy == null)
                continue;

            EnemyHealth enemyHealth =
                enemy.GetComponent<EnemyHealth>();

            float extraDelay = enemyHealth != null
                ? enemyHealth.ExtraSpawnDelay
                : 0f;

            yield return new WaitForSeconds(
                wave.timeBetweenEnemies + extraDelay
            );

            float randomX = Random.Range(
                leftSpawnPoint.position.x,
                rightSpawnPoint.position.x
            );

            Vector3 spawnPosition = new Vector3(
                randomX,
                leftSpawnPoint.position.y,
                leftSpawnPoint.position.z
            );

            GameObject spawnedEnemy = Instantiate(
                enemy,
                spawnPosition,
                leftSpawnPoint.rotation
            );

            EnemyHealth spawnedHealth =
                spawnedEnemy.GetComponent<EnemyHealth>();

            if (spawnedHealth != null && spawnedHealth.IsBoss)
            {
                ActivateBossHealthBar(spawnedHealth);
            }
        }
    }

    void ActivateBossHealthBar(EnemyHealth boss)
    {
        foreach (BossWave bossWave in bossWaves)
        {
            if (bossWave.waveNumber != currentWave + 1)
                continue;

            if (activeBoss != null)
            {
                Debug.LogWarning("Another boss is still active.");
                return;
            }

            if (bossWave.healthBarObject == null ||
                bossWave.healthBarFill == null)
            {
                Debug.LogWarning("Boss health bar is not assigned.");
                return;
            }

            activeBoss = boss;
            activeBossWave = bossWave;

            // Replace the wave button with the boss health bar.
            waveButton.SetActive(false);

            bossWave.healthBarObject.SetActive(true);
            bossWave.healthBarFill.fillAmount = 1f;

            boss.AssignBossHealthBar(
                bossWave.healthBarFill,
                this
            );

            // Show the boss's individual dialogue panel.
            if (bossWave.dialoguePanel != null)
            {
                bossDialogueCoroutine = StartCoroutine(
                    ShowBossDialogue(bossWave)
                );
            }

            return;
        }

        Debug.LogWarning(
            "No boss health bar assigned for wave "
            + (currentWave + 1)
        );
    }

    IEnumerator ShowBossDialogue(BossWave bossWave)
    {
        bossWave.dialoguePanel.SetActive(true);

        yield return new WaitForSecondsRealtime(
            bossWave.dialogueDuration
        );

        bossWave.dialoguePanel.SetActive(false);

        bossDialogueCoroutine = null;
    }

    public void OnBossDeath(EnemyHealth boss)
    {
        if (boss != activeBoss)
            return;

        if (bossDialogueCoroutine != null)
        {
            StopCoroutine(bossDialogueCoroutine);
            bossDialogueCoroutine = null;
        }

        if (activeBossWave != null)
        {
            if (activeBossWave.healthBarObject != null)
                activeBossWave.healthBarObject.SetActive(false);

            if (activeBossWave.dialoguePanel != null)
                activeBossWave.dialoguePanel.SetActive(false);
        }

        activeBoss = null;
        activeBossWave = null;

        // Restore the Start Wave button.
        waveButton.SetActive(true);
    }

    void Update()
    {
        if (currentWave + 1 == waveToShowPanel)
        {
            tutorialButton.SetActive(true);
        }

        wavecounter.text =
            "Wave " + wavenumber + "/" + maxwaves;

        clock.fillAmount = clocktime / maxClockTime;

        if (clocktime <= 0)
        {
            clockrunout = true;
        }
        else
        {
            clockrunout = false;
        }

        if (clockticking)
        {
            clocktime = Mathf.Max(0, clocktime - 1);
        }
        else
        {
            clocktime = maxClockTime;
        }
    }

    public void DismissPanel()
    {
        gameUI.SetActive(true);
        panel.SetActive(false);
        camera.enabled = true;
        Time.timeScale = 1f;
    }

    public void ShowTutorialPanel()
    {
        gameUI.SetActive(false);
        panel.SetActive(true);
        camera.enabled = false;
        Time.timeScale = 0f;
    }
}