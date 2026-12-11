using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Enemy Spawning")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private float spawnDelay = 0f;

    [Header("Health References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Health enemyHealth;
    [SerializeField] private HealthBarUI enemyHealthBar;

    [Header("Win / Lose UI (Assign Either TMP or Legacy Text)")]
    [SerializeField] private GameObject resultContainer;
    [SerializeField] private TMP_Text tmpResultText;
    [SerializeField] private Text legacyResultText;

    [Header("Messages")]
    [SerializeField] private string winMessage = "You Won";
    [SerializeField] private string loseMessage = "You Lose";

    private bool gameEnded;

    private void Awake()
    {
        if (resultContainer != null)
        {
            resultContainer.SetActive(false);
        }
        else if (tmpResultText != null)
        {
            tmpResultText.gameObject.SetActive(false);
        }
        else if (legacyResultText != null)
        {
            legacyResultText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (enemyHealth == null && enemyPrefab != null && enemySpawnPoint != null)
        {
            StartCoroutine(SpawnEnemyRoutine());
        }
    }

    private IEnumerator SpawnEnemyRoutine()
    {
        if (spawnDelay > 0f)
        {
            yield return new WaitForSeconds(spawnDelay);
        }

        GameObject spawnedEnemy = Instantiate(enemyPrefab, enemySpawnPoint.position, Quaternion.identity);
        Health spawnedHealth = spawnedEnemy.GetComponent<Health>();

        if (spawnedHealth != null)
        {
            enemyHealth = spawnedHealth;
            enemyHealth.OnDied += HandleEnemyDied;

            if (enemyHealthBar != null)
            {
                enemyHealthBar.SetTargetHealth(spawnedHealth);
            }
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.IgnoreEnemyBodyCollisions();
        }
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied += HandlePlayerDied;
        }

        if (enemyHealth != null)
        {
            enemyHealth.OnDied += HandleEnemyDied;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandlePlayerDied;
        }

        if (enemyHealth != null)
        {
            enemyHealth.OnDied -= HandleEnemyDied;
        }
    }

    private void HandlePlayerDied(Health _)
    {
        if (gameEnded) return;
        ShowEndScreen(loseMessage);
    }

    private void HandleEnemyDied(Health _)
    {
        if (gameEnded) return;
        ShowEndScreen(winMessage);
    }

    private void ShowEndScreen(string message)
    {
        gameEnded = true;

        if (tmpResultText != null)
        {
            tmpResultText.text = message;
            tmpResultText.gameObject.SetActive(true);
        }

        if (legacyResultText != null)
        {
            legacyResultText.text = message;
            legacyResultText.gameObject.SetActive(true);
        }

        if (resultContainer != null)
        {
            resultContainer.SetActive(true);
        }
    }
}