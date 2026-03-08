using UnityEngine;
using System.Collections;


public class FrameChecker : MonoBehaviour
{
    float deltaTime = 0.0f;
    public int targetFPS = 120;

    void Awake()
    {
        Application.targetFrameRate = targetFPS;
        Time.fixedDeltaTime = 1f/targetFPS;
    }


    void Update()
    {
        Application.targetFrameRate = targetFPS;
        Time.fixedDeltaTime = 1f/targetFPS;
        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
    }
}

