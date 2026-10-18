using UnityEngine;

public class FishData : MonoBehaviour {
    public string fishName = "fih";

    // not used by fish
    public int fishId = 0;
    public int value = 1;
    public int baitLevel = 2;
    public int spawnerMax = 10;
    public float spawnerProb = 10f;

    // related to AI
    public int minBaitLevel = 1;
    public int maxBaitLevel = 1;
    public float moveSpeed = 10f;
    public float chaseSpeedMult = 1f;
    public float chaseRadius = 50f;
    public float hookRadius = 1f;
    public int patrolDirChangeProb = 1; 
    public float patrolDirChangeMinTime = 3f; // in seconds btw
    public float patrolDirChangeMaxTime = 7f; // in seconds btw
    public int patrolDirXChangeProb = 50;
    public int patrolDirRange = 20; // has to be even number otherwise bad bad things will happen to you in your sleep
    public float patrolSpeedDecrease = 1f;
    public float hardMinDepth = 20f;
    public float hardMaxDepth = 280f;
    public float hardLeftBound = 10f;
    public float hardRightBound = 500f;
    public float normalMinDepth = 20f;
    public float normalMaxDepth = 60f;
    public float normalLeftBound = 10f;
    public float normalRightBound = 100f;
    
}