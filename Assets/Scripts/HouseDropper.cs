using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HouseDropper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject hook;
    [SerializeField] GameObject spawnHere;
    [SerializeField] GameObject blockPrefab;
    [SerializeField] Transform start;
    [SerializeField] Transform end;

    [Header("UI Settings")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [Tooltip("The height of exactly ONE block in Unity units. Usually 1.0 for standard cubes.")]
    [SerializeField] private float singleBlockHeight = 1f;

    [Header("Win Settings")]
    [Tooltip("How many blocks high does the tower need to be to win?")]
    [SerializeField] private int targetScoreToWin = 15;
    [Tooltip("How many seconds must the tower stay at or above the target height to count as a stable win?")]
    [SerializeField] private float winStabilizeTime = 2f;
    [Tooltip("Drag your Win UI Panel GameObject here!")]
    [SerializeField] private GameObject winPanel;

    [Header("Hook Movement")]
    [SerializeField] float swingSpeed = 2f;

    private float _movementProgress = 0f;
    private bool _movingTowardsEnd = true;
    private bool _isGameWon = false;

    [Header("Dynamic Height Settings")]
    [Tooltip("How high above the highest landed block should the spawner float?")]
    [SerializeField] private float heightAboveTower = 5f;
    [SerializeField] private float heightAdjustmentSpeed = 4f;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnCooldown = 0.5f;
    private float _spawnCooldownTimer = 0f;

    private List<Transform> _landedBlocks = new List<Transform>();
    private float _startingHeight;
    private int _currentScore = 0;
    private float _stabilizeTimer = 0f;

    void Start()
    {
        _startingHeight = transform.position.y;
        UpdateScoreUI(); // Call our updated UI method

        if (winPanel != null) winPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

        if (_isGameWon) return;

        _spawnCooldownTimer += Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space) && _spawnCooldownTimer >= spawnCooldown)
        {
            SpawnBlock();
            _spawnCooldownTimer = 0f;
        }

        HookMovement();
        HandleDynamicHeight();

        EvaluateWinTimer();
    }

    private void RestartGame()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }

    private void HookMovement()
    {
        if (start == null || end == null || hook == null) return;

        if (_movingTowardsEnd)
        {
            _movementProgress += swingSpeed * Time.deltaTime;
            if (_movementProgress >= 1f)
            {
                _movementProgress = 1f;
                _movingTowardsEnd = false;
            }
        }
        else
        {
            _movementProgress -= swingSpeed * Time.deltaTime;
            if (_movementProgress <= 0f)
            {
                _movementProgress = 0f;
                _movingTowardsEnd = true;
            }
        }

        hook.transform.localPosition = Vector3.Lerp(start.localPosition, end.localPosition, _movementProgress);
    }

    private void SpawnBlock()
    {
        GameObject newBlock = Instantiate(blockPrefab, spawnHere.transform.position, spawnHere.transform.rotation);

        if (newBlock.TryGetComponent<TowerBlock>(out TowerBlock blockScript))
        {
            blockScript.Setup(this);
        }
    }

    public void HandleBlockLanding(GameObject landedBlock)
    {
        if (!_landedBlocks.Contains(landedBlock.transform))
        {
            _landedBlocks.Add(landedBlock.transform);
        }
    }

    private void HandleDynamicHeight()
    {
        _landedBlocks.RemoveAll(item => item == null);

        float floorLevelY = _startingHeight - heightAboveTower;
        float highestY = floorLevelY;

        foreach (Transform blockTransform in _landedBlocks)
        {
            if (blockTransform.position.y > floorLevelY && blockTransform.position.y > highestY)
            {
                highestY = blockTransform.position.y;
            }
        }

        float heightDifference = highestY - floorLevelY;
        int calculatedScore = Mathf.Max(0, Mathf.RoundToInt(heightDifference / singleBlockHeight));

        if (calculatedScore != _currentScore)
        {
            _currentScore = calculatedScore;
            UpdateScoreUI();
        }

        float targetRootY = highestY + heightAboveTower;
        Vector3 targetPosition = new Vector3(transform.position.x, targetRootY, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, heightAdjustmentSpeed * Time.deltaTime);
    }

    private void EvaluateWinTimer()
    {
        if (_currentScore >= targetScoreToWin)
        {
            _stabilizeTimer += Time.deltaTime;

            // Update the UI text EVERY frame so the player can see the seconds ticking down!
            UpdateScoreUI();

            if (_stabilizeTimer >= winStabilizeTime)
            {
                TriggerVictory();
            }
        }
        else
        {
            // Reset logic
            if (_stabilizeTimer > 0f)
            {
                _stabilizeTimer = 0f;
                UpdateScoreUI(); // Reset UI text back to normal immediately
            }
        }
    }

    private void TriggerVictory()
    {
        _isGameWon = true;

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        UpdateScoreUI(); // Lock the final UI display state
    }

    // Simplified this function to read directly from the script's variables automatically
    private void UpdateScoreUI()
    {
        if (scoreText == null) return;

        // If we hit 15 and are actively waiting out the countdown
        if (_currentScore >= targetScoreToWin && !_isGameWon)
        {
            // Calculate remaining seconds left
            float timeRemaining = Mathf.Max(0f, winStabilizeTime - _stabilizeTimer);

            // "F1" formats the float number to show exactly 1 decimal spot (like: 2.0, 1.9, 1.8...)
            scoreText.text = "Score: " + _currentScore + " (Hold for " + timeRemaining.ToString("F1") + "s)";
        }
        else
        {
            // Standard score display
            scoreText.text = "Score: " + _currentScore;
        }
    }
}