using UnityEngine;

public class GameManager : MonoBehaviour
{
    [HideInInspector] public int score = 0;
    float maxTime = 1f;
    float time;



    private void Start()
    {
        time = maxTime;
        score = 0;
    }

    private void Update()
    {
        time -= Time.deltaTime;

        if (time <= 0)
        {
            score++;
            time = maxTime;
        }
    }


}
