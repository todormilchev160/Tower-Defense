
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private float extraSpawnDelay = 0f;

    public float ExtraSpawnDelay => extraSpawnDelay;

    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 10;
    private float health;

    [Header("Enemy Settings")]
    [SerializeField] private bool isLastEnemy;
    [SerializeField] private bool boss;
    [SerializeField] private int amountOfMoney;

    public bool IsBoss => boss;

    public Image healthbarFill;
    public TextMeshProUGUI damageText;
    public float damagefeedbacktime = 1;
    public Animator animator;
    public string victoryScene;
    public bool bigEnemy;

    private bool isDead = false;
    private WaveSpawner waveSpawner;

    void Start()
    {
        health = maxHealth;
    }

    public void AssignBossHealthBar(
        Image healthBar,
        WaveSpawner spawner)
    {
        healthbarFill = healthBar;
        waveSpawner = spawner;

        healthbarFill.fillAmount = 1f;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        GameManager.currency += amountOfMoney;

        // Hide the boss health bar and restore the wave button.
        if (boss && waveSpawner != null)
        {
            waveSpawner.OnBossDeath(this);
        }

        if (isLastEnemy)
        {
            GameManager.waveCleared = true;
        }

        EnemyCombat combat = GetComponent<EnemyCombat>();

        if (combat != null)
        {
            combat.Die();
        }

        if (isLastEnemy)
        {
            SceneManager.LoadScene(victoryScene);
        }

        Destroy(gameObject);
    }

    public bool IsDead()
    {
        return isDead;
    }

    void Update()
    {
        if (healthbarFill != null)
        {
            healthbarFill.fillAmount = health / maxHealth;
        }
    }
}
