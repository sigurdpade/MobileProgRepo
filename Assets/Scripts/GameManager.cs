using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] float spawnDelay;
    [SerializeField] float spawnRate;
    [SerializeField] TextMeshProUGUI scoreText;
    Vector2 screenPos;
    bool gameStarted;

    void SpawnEnemy()
    {
        float randomX = Random.Range(0f, 1f);
        Vector2 viewPortPos = new Vector2(randomX,1f);
        Vector2 worldPos = Camera.main.ViewportToWorldPoint(viewPortPos);
        GameObject chosenPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(chosenPrefab, worldPos, Quaternion.identity);

        UpdateScore();
    }

    void StartSpawning()
    {
        InvokeRepeating("SpawnEnemy",spawnDelay, spawnRate);
    }

    void UpdateScore()
    {
        player.attributes.SetCurrentScore(player.attributes.GetCurrentScore()+1);
        scoreText.text = player.attributes.GetCurrentScore().ToString();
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
