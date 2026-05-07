using UnityEngine;
using TMPro;

public class UpdateText : MonoBehaviour
{
    public TextMeshProUGUI scoretext;
    GameManager gameManager;
    PlayerMovement check;
    public TextMeshProUGUI finalScore;
    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        check = FindAnyObjectByType<PlayerMovement>();
    }

    private void Update()
    {
        if (check.isEnd) return; finalScore.text = "FINAL SCORE : " + gameManager.score.ToString(); 
        scoretext.text = "SCORE : " + gameManager.score.ToString();
    }
}
