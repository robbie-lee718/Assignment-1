using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject fallingObject;
    public GameObject fallingObjectSmall;
    public GameObject fallingObjectLarge;
    float spawnInterval = 1f;
    float timer = 0f;
    int randomObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void spawnFallingObject()
    {
        randomObject = Random.Range(0, 3);
        float xPos = Random.Range(-8f, 8f);
        Vector3 spawnPosition = new Vector3(xPos, transform.position.y, transform.position.z);
        switch (randomObject)
        {
            case 0:
                Instantiate(fallingObject, spawnPosition, Quaternion.identity);
                break;
            case 1:
                Instantiate(fallingObjectSmall, spawnPosition, Quaternion.identity);
                break;
            case 2:
                Instantiate(fallingObjectLarge, spawnPosition, Quaternion.identity);
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            spawnFallingObject();
            timer = 0f;
        }
    }
}
