using UnityEngine;

public class FishData : MonoBehaviour {
    public string fishName = "fih";

    // not used by fish
    public float sizeY = 1f;
    public float sizeXMultiplier = 1f;
    public float weight = 1f;
    public int value = 1;
    public int rarity = 1;
    public int baitLevel = 2;
    public int minBaitLevel = 1;
    public int maxBaitLevel = 1;

    // related to AI
    public float moveSpeed = 10f;
    public float chaseSpeedMult = 1f;
    public float returnSpeedMult = 1f;
    public int patrolDirChangeProb = 1; 
    public float patrolDirChangeMinTime = 3f; // in seconds btw
    public float patrolDirChangeMaxTime = 7f; // in seconds btw
    public int patrolDirXChangeProb = 50;
    public int patrolDirRange = 20; // has to be even number otherwise bad bad things will happen to you in your sleep
    public float patrolSpeedDecrease = 1f;
    public float minDepth = 20f;
    public float maxDepth = 280f;
    public float leftBound = 10f;
    public float rightBound = 500f;
    public int hookDirRange = 200; // also make this even too
    public float detectionRadius = 50f;
    public float hookRadius = 1f;
    public float normalDepthMin = 1f;
    public float normalDepthMax = 2f;
}