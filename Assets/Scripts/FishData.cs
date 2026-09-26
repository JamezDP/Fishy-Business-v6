using UnityEngine;

public class FishData : MonoBehaviour {
    public string fishName = "fih";

    // not used by fish
    public float sizeY = 1f;
    public float sizeXMultiplier = 1f;
    public float weight = 1f;
    public int value = 1;
    public int rarity = 1;

    // related to AI
    public float moveSpeed = 1f;
    public float chaseSpeedMult = 1f;
    public float returnSpeedMult = 1f;

    public int patrolDirChangeProb = 10;
    public float patrolDirChangeMinTime = 3f; // in seconds btw
    public float patrolDirChangeMaxTime = 7f; // in seconds btw
    public int patrolDirXChangeProb = 70;
    public int patrolDirRange = 20; // has to be even number otherwise bad bad things will happen to you in your sleep
    public float patrolSpeedDecrease = 1f;

    public float maxDepth = 80f;
    public float downDepth = 150f;

    public int hookDirRange = 200; // also make this even too
    public float hookAverageFightTime = 3f;
    public float hookAverageRestTime = 5f;

    public float detectionRadius = 2f;
    public float hookRadius = 1f;

    public float normalDepthMin = 1f;
    public float normalDepthMax = 2f;
}