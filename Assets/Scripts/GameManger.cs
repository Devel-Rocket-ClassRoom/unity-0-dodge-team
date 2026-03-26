using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManger : MonoBehaviour
{
    public GameObject Item1;
    public GameObject Item2;
    public GameObject Item3;

    [SerializeField]
    private GameObject gameOverText;
    [SerializeField]
    public TextMeshProUGUI timeText;
    [SerializeField]
    private TextMeshProUGUI recordText;
    [SerializeField]
    private PlayerController playerController;
    [SerializeField]
    private TextMeshProUGUI healthText;

    private float surviveTime;
    private bool isGameOver;

    private void Start()
    {
        surviveTime = 0f;
        isGameOver = false;
        
        gameOverText.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver)
        {
            healthText.text = $"Health: 0";
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
            return;
        }

        surviveTime += Time.deltaTime;
        timeText.text = $"Time: {surviveTime:F1}";
        healthText.text = $"Health: {playerController.GetHealth()}";
    }

    public void EndGame()
    {
        isGameOver = true;
        gameOverText.SetActive(true);

        float bestRecord = PlayerPrefs.GetFloat("BestTime");

        if (surviveTime > bestRecord)
        {
            bestRecord = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestRecord);
        }

        recordText.text = $"Best Record: {bestRecord:F1}";
    }
}
