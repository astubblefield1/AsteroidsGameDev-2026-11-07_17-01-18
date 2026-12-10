using System;
using System.Collections.Generic;
using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    public int maxAsteroids = 5;
    private List<Vector2> validSpawnPoints = new List<Vector2>();
    private List<Vector2> currentValidSpawnPoints = new List<Vector2>();
    public GameObject[] asteroids = new GameObject[6];
    private List<GameObject> currentAsteroids = new List<GameObject>(); 
    public GameObject player;
    private float timer = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = -4; i<=4; i++)
        {
            for(int j = -4; j<=4; j++)
            {
                validSpawnPoints.Add(new Vector2(i,j));
            }
        }
        currentValidSpawnPoints = validSpawnPoints;
    }

    // Update is called once per frame
    void Update()
    {
        if(maxAsteroids>currentAsteroids.Count){
            timer-=Time.deltaTime;
            if (timer <= 0)
            {
                if (createNewAsteroid())
                {
                    timer = 3;
                }
                else
                {
                    timer = 0;
                }
            }
        }
    }
    private bool createNewAsteroid()
    {
        return createNewAsteroidPart2(randomAsteroid());
    }
    private bool createNewAsteroidPart2(GameObject a)
    {
        currentValidSpawnPoints = validSpawnPoints;
        bool spawnPointFound = false;
        float thisMinDist = a.GetComponent<Asteroids>().getMinDist();
        Vector2 spawnPoint = new Vector2 (0,0);
        while(!spawnPointFound){
            if(currentValidSpawnPoints.Count>0){
                int temp = UnityEngine.Random.Range(0, currentValidSpawnPoints.Count);
                Vector2 testPos = currentValidSpawnPoints[UnityEngine.Random.Range(0, currentValidSpawnPoints.Count)];
                bool validity = true;
                if(currentAsteroids.Count > 0){
                    for(int i = 0; i<currentAsteroids.Count; i++)
                    {
                        if (currentAsteroids[i] != null)
                        {
                            Asteroids b = currentAsteroids[i].GetComponent<Asteroids>();
                            float otherMinDist = b.getMinDist();
                            float totalMinDist = thisMinDist+otherMinDist;
                            float xDistance = testPos.x -currentAsteroids[i].GetComponent<Transform>().position.x;
                            float yDistance = testPos.y -currentAsteroids[i].GetComponent<Transform>().position.y;
                            if ((xDistance * xDistance + yDistance * yDistance) < (totalMinDist * totalMinDist))
                            {
                                validity = false;
                            }
                        }
                        else
                        {
                            currentAsteroids.RemoveAt(i);
                            i--;
                        }
                    }
                }
                if(validity)
                {
                    float totalMinDist = thisMinDist+2;
                    float xDistance = testPos.x -player.GetComponent<Transform>().position.x;
                    float yDistance = testPos.y -player.GetComponent<Transform>().position.y;
                    if ((xDistance * xDistance + yDistance * yDistance) < (totalMinDist * totalMinDist))
                        {
                            validity = false;
                        }
                }
                if (validity)
                {
                    Console.WriteLine("Here 10");
                    spawnPoint = testPos;
                    spawnPointFound = true;
                }
                else
                {
                    currentValidSpawnPoints.RemoveAt(temp);
                    Console.WriteLine("Here 11");
                }
            }
            else
            {
                Console.WriteLine("Here 12");
                return false;
            }
        }
        Console.WriteLine("Here 13");
        GameObject newAsteroid = Instantiate(a, spawnPoint, Quaternion.Euler(0,0,UnityEngine.Random.Range(0f, 360f)));
        currentAsteroids.Add(newAsteroid);
        Console.WriteLine("Here 14");
        return true;   
    }
    private GameObject randomAsteroid()
    {
        return asteroids[UnityEngine.Random.Range(0,6)];
    }
    public void largeAsteroidDestroyed(Vector2 pos)
    {
        GameObject newAsteroid = Instantiate(asteroids[2], pos, Quaternion.Euler(0,0,UnityEngine.Random.Range(0f, 360f)));
        currentAsteroids.Add(newAsteroid);
        newAsteroid = Instantiate(asteroids[3], pos, Quaternion.Euler(0,0,UnityEngine.Random.Range(0f, 360f)));
        currentAsteroids.Add(newAsteroid);
        for(int i = 0; i<currentAsteroids.Count; i++)
        {
            if(currentAsteroids[i]== null)
            {
                currentAsteroids.RemoveAt(i);
                i--;
            }
        }
    }
    public void mediumAsteroidDestroyed(Vector2 pos)
    {
        GameObject newAsteroid = Instantiate(asteroids[4], pos, Quaternion.Euler(0,0,UnityEngine.Random.Range(0f, 360f)));
        currentAsteroids.Add(newAsteroid);
        newAsteroid = Instantiate(asteroids[5], pos, Quaternion.Euler(0,0,UnityEngine.Random.Range(0f, 360f)));
        currentAsteroids.Add(newAsteroid);
        for(int i = 0; i<currentAsteroids.Count; i++)
        {
            if(currentAsteroids[i]== null)
            {
                currentAsteroids.RemoveAt(i);
                i--;
            }
        }
    }
    public void smallAsteroidDestroyed()
    {
        for(int i = 0; i<currentAsteroids.Count; i++)
        {
            if(currentAsteroids[i]== null)
            {
                currentAsteroids.RemoveAt(i);
                i--;
            }
        }
    }
}
