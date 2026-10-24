
using UnityEngine;
using System;   
using Random = UnityEngine.Random;


public class FishAI : MonoBehaviour {
    public enum fishState {
        patrol, 
        chase,
        hooked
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
    private bool facingLeft = true;

    private float lastDirChangeTime = 0f;

    private float aiUpdateInterval = 0.25f;
    private float nextAIUpdateTime;

    private float activeOutCamera = 60f;

    [SerializeField] private Camera gameCamera;

    private void Start() {
        fish = GetComponent<FishData>();
        state = fishState.patrol;

        fishX = transform.position.x;
        fishY = transform.position.y;

        hook = GameObject.FindWithTag("Hook");
        hookVar = hook.gameObject.GetComponent<HookControl>();
        
        fishDirection = Random.Range(0, 360);
        fishMagnitude = fish.moveSpeed;

        if (gameCamera == null) {
            gameCamera = Camera.main;
        }

        facingLeft = Mathf.Abs(Mathf.DeltaAngle(transform.localEulerAngles.y, 0f)) < 90f;
    }

    private void Update() {
        if (gameCamera != null)
        {
            fishX = transform.position.x;
            fishY = transform.position.y;

            var cameraX = gameCamera.transform.position.x;
            var cameraY = gameCamera.transform.position.y;
            var zoneWidth = gameCamera.orthographicSize * gameCamera.aspect + activeOutCamera;
            var zoneHeight = gameCamera.orthographicSize + activeOutCamera;

            if (fishX > cameraX - zoneWidth && fishX < cameraX + zoneWidth && fishY > cameraY - zoneHeight && fishY < cameraY + zoneHeight)
            {
                if (Time.time >= nextAIUpdateTime)
                {
                    nextAIUpdateTime = Time.time + aiUpdateInterval;
                    fishStateUpdate();
                }
                fishMove();
            } else {
                state = fishState.patrol;
            }
        }
    }

    private void fishStateUpdate() {
        if (!(state == fishState.hooked)) {
            float dist_mouth_squared = (FishMouth.position - hook.transform.position).sqrMagnitude;

            if (hookVar.baitLevel <= fish.maxBaitLevel && hookVar.baitLevel >= fish.minBaitLevel) {
                if (dist_mouth_squared < fish.hookRadius * fish.hookRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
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
                else if (dist_mouth_squared < fish.chaseRadius * fish.chaseRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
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
        fishX = transform.position.x;
        fishY = transform.position.y;
        if (state != fishState.hooked) {
            if (state == fishState.patrol) {
                float timeSinceChange = Time.time - lastDirChangeTime;
                if ((timeSinceChange > fish.patrolDirChangeMinTime && Random.Range(0, 10000) < fish.patrolDirChangeProb) || (timeSinceChange > fish.patrolDirChangeMaxTime)) {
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
                fishDirection = Mathf.Atan2((hook.transform.position - FishMouth.position).y, (hook.transform.position - FishMouth.position).x) * Mathf.Rad2Deg;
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
                if (!facingLeft) {
                    transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                    facingLeft = true;
                }
            } else {
                if (facingLeft) {
                    transform.localEulerAngles = new Vector3(0f, 180f, 0f);
                    facingLeft = false;
                }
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