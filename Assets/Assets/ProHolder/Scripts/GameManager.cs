using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject block;
    public float maxX;
    public Transform spawnPoint;
    public float spawnRate;

    bool gameStarted = false;

    public GameObject tapTextImage;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;


    int score = 0;
    int highScore = 0;


    // Start is called before the first frame update
    void Start()
    {
        // Load high score and player name from PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);


        // Display high score and player name
        highScoreText.text = "High Score: " + highScore.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
            tapTextImage.SetActive(false);
        }
    }

    private void StartSpawning()
    {
        InvokeRepeating("SpawnBlock", 0.5f, spawnRate);
    }

    void SpawnBlock()
    {
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.x = Random.Range(-maxX, maxX);
        Instantiate(block, spawnPos, Quaternion.identity);

        score++;
        scoreText.text = score.ToString();

        // Check if the current score is higher than the high score
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            highScoreText.text = "High Score: " + highScore.ToString();
        }
    }
}
