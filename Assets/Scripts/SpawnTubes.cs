using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;


public class SpawnTubes : MonoBehaviour
{
    [SerializeField] GameObject spawnTube;
    [SerializeField] Transform spawnPos;
    [SerializeField] float maxTime = 3f;
    float time;
    PlayerMovement check;

    private void Start()
    {
        time = maxTime;
        check = FindAnyObjectByType<PlayerMovement>();
    }

    private void Update()
    {
        if (check.isEnd) return;

        time -= Time.deltaTime;


        if (time <= 0)
        {          
            Instantiate(spawnTube, GetTubesPosition(), Quaternion.identity );
            time = maxTime;
        }
    }

    Vector2 GetTubesPosition()
    {
        float getRandomY = Random.Range(-3f, 2.3f);
        spawnPos.position = new Vector2(spawnPos.position.x, getRandomY);
        return spawnPos.position;
    }
}
