using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] float spawnDelay;
    [SerializeField] float spawnRate;
    [SerializeField] TextMeshProUGUI scoreText;
    Vector2 screenPos;
    int score = 0;
    bool gameStarted;

    void SpawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);
        Vector2 viewPortPos = new Vector2(randomX,1f);
        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);

        Instantiate(enemyPrefab, worldPos, Quaternion.identity);

        UpdateScore();
    }

    void StartSpawning()
    {
        InvokeRepeating("SpawnEnemy",spawnDelay, spawnRate);
    }

    void UpdateScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    private void Update()
    {
        if (transform.GetComponent<InputSystem>().IsPressing(out screenPos) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
        }
    }
}
