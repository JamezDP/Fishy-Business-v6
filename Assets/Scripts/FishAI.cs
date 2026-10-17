
using UnityEngine;
using System;   
using Random = UnityEngine.Random;


public class FishAI : MonoBehaviour {
    public enum fishState {
        patrol, 
        chase,
        hooked,
	inactive
    }

    private float fishX;
    private float fishY;

    private FishData fish;
    public fishState state;
    private int fishDepth;
    private GameObject hook; 
    private HookControl hookVar;
    [SerializeField] private Transform FishMouth;

    [SerializeField] private SpriteRenderer fishSpriteRenderer;
    private float fishDirection;
    private float fishMagnitude; 

    private float lastDirChangeTime = 0f;

    private void Start() {
        fish = GetComponent<FishData>();
        state = fishState.patrol;

        fishX = transform.position.x;
        fishY = transform.position.y;

        hook = GameObject.FindWithTag("Hook");
        hookVar = hook.gameObject.GetComponent<HookControl>();
        
        fishDirection = Random.Range(0, 360);
        fishMagnitude = fish.moveSpeed;
    }

    private void Update() {
        fishStateUpdate();
        fishMove();
    }

    private void fishStateUpdate() {
        if (!(state == fishState.hooked)) {
            fishX = transform.position.x;
            fishY = transform.position.y;

            float dist_mouth = (FishMouth.position - hook.transform.position).magnitude;
            float dist_fish = (transform.position - hook.transform.position).magnitude;

            if (hookVar.baitLevel <= fish.maxBaitLevel && hookVar.baitLevel >= fish.minBaitLevel) {
                if (dist_mouth < fish.hookRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
                    if (fish.baitLevel > hookVar.rodStrength)
                    {
                        hookVar.snapped = true;
                        hookVar.baitLevel = -1;
                        if (hookVar.hookedFish == hookVar.shrimp)
                        {
                            hookVar.hookedFish.SetActive(false);
                        }
                        else {
                            Destroy(hookVar.hookedFish);
                        }
                        hookVar.hookSprites.SetActive(false);
                    }
                    else {
                        state = fishState.hooked;
                        hookVar.baitLevel = fish.baitLevel;
                        if (hookVar.hookedFish == hookVar.shrimp)
                        {
                            hookVar.hookedFish.SetActive(false);
                        }
                        else {
                            Destroy(hookVar.hookedFish);
                        }
                        gameObject.transform.parent = hook.transform;
                        hookVar.hookedFish = gameObject;
                        gameObject.transform.localEulerAngles = new Vector3 (0f, gameObject.transform.rotation.y, 270f);
                        gameObject.transform.localPosition = new Vector3(fishX - FishMouth.position.x, fishY - FishMouth.position.y, 0f);
                    }
                }
                else if (dist_fish < fish.chaseRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
                    state = fishState.chase;
                }
            }
            /*
            else if (fishY > fish.normalDepthMax || fishY < fish.normalDepthMin) {
                state = fishState.home;
            } 
            */
            // bug: never stops going up, need speed decr for homing
            // bug: fishY backwards
            else {
                state = fishState.patrol;
            }
        }
    }

    private void fishMove() {
        if (state != fishState.hooked) {
            if (state == fishState.patrol) {
                if ((Random.Range(0, 10000) < fish.patrolDirChangeProb && (Time.time - lastDirChangeTime) > fish.patrolDirChangeMinTime) || ((Time.time - lastDirChangeTime) > fish.patrolDirChangeMaxTime)) {
                    lastDirChangeTime = Time.time;
                    fishMagnitude = fish.moveSpeed;
                    if (Random.Range(0, 100) < fish.patrolDirXChangeProb) {
                        if (Mathf.Cos(fishDirection * Mathf.Deg2Rad) > 0) {
                            fishDirection = Random.Range(0, fish.patrolDirRange) + 180 - (fish.patrolDirRange / 2);
                        }
                        else {
                            fishDirection = Random.Range(0, fish.patrolDirRange / 2);
                            if (Random.Range(0, 2) == 1) {
                                fishDirection += 360 - (fish.patrolDirRange / 2);
                            }
                        }  
                    }
                    else {
                        if (Mathf.Cos(fishDirection * Mathf.Deg2Rad) < 0) {
                            fishDirection = Random.Range(0, fish.patrolDirRange) + 180 - (fish.patrolDirRange / 2);
                        }
                        else {
                            fishDirection = Random.Range(0, fish.patrolDirRange / 2);
                            if (Random.Range(0, 2) == 1) {
                                fishDirection += 360 - (fish.patrolDirRange / 2);
                            }
                        }  
                    }
                }

                fishMagnitude = Mathf.Max(0, fishMagnitude - fish.patrolSpeedDecrease * Time.deltaTime);
            }
            else if (state == fishState.chase) {
                fishDirection = Mathf.Atan2((hook.transform.position - transform.position).y, (hook.transform.position - transform.position).x) * Mathf.Rad2Deg;
                fishDirection = Mathf.Repeat(fishDirection, 360f);
                fishMagnitude = fish.moveSpeed * fish.chaseSpeedMult;
            } 
            (float xVel, float yVel) = polarToCartesian(fishDirection, fishMagnitude);
            
            if (-fishY < fish.hardMinDepth)
            {
                yVel = -Mathf.Abs(yVel);
            }
            else if (-fishY > fish.hardMaxDepth)
            {
                yVel = Mathf.Abs(yVel);
            }

            if (fishDirection > 0 && fishDirection < 180) {
                if (fishX < fish.hardLeftBound)
                {
                    xVel = Mathf.Abs(xVel);
                    fishDirection = 90 - Mathf.Abs(fishDirection - 90);
                }
                else if (fishX > fish.hardRightBound)
                {
                    xVel = -Mathf.Abs(xVel);
                    fishDirection = 90 + Mathf.Abs(fishDirection - 90);
                }
            }
            else if (fishDirection > 180 && fishDirection < 360) {
                if (fishX < fish.hardLeftBound)
                {
                    xVel = Mathf.Abs(xVel);
                    fishDirection = 270 + Mathf.Abs(fishDirection - 270);
                }
                else if (fishX > fish.hardRightBound)
                {
                    xVel = -Mathf.Abs(xVel);
                    fishDirection = 270 - Mathf.Abs(fishDirection - 270);
                }
            }

            if (fishDirection > 90 && fishDirection < 270) {
                transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            } else {
                transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            }

            transform.position += new Vector3(xVel, yVel, 0) * Time.deltaTime;
        }
        else if (state == fishState.hooked) {
            
        }
    }
    (float xVel, float yVel) polarToCartesian(float direction, float magnitude) {
        return (Mathf.Cos(direction * Mathf.Deg2Rad) * magnitude, Mathf.Sin(direction * Mathf.Deg2Rad) * magnitude); 
    }

}