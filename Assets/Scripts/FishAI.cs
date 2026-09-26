
using UnityEngine;
using System;   
using Random = UnityEngine.Random;


public class FishAI : FishData {
    public enum fishState {
        patrol, 
        chase,
        home,
        hooked,
	inactive
    }

    private float fishX;
    private float fishY;

    public FishData fish;
    public fishState state;
    private int fishDepth;
    private GameObject hook; 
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

            if (dist_mouth < fish.hookRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
                state = fishState.hooked;
            }
            else if (dist_fish < fish.detectionRadius && GameManager.Instance.currentState == GameManager.gameState.fishing) {
                state = fishState.chase;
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

                fishMagnitude = fish.moveSpeed * fish.chaseSpeedMult;
            } 
            else {
                if ((Random.Range(0, 100) < fish.patrolDirChangeProb && (Time.time - lastDirChangeTime) > fish.patrolDirChangeMinTime) || ((Time.time -      lastDirChangeTime) > fish.patrolDirChangeMaxTime)) {
                    lastDirChangeTime = Time.time;

                    if (fishY > fish.normalDepthMax) {
                        fishDirection = Random.Range(0, fish.patrolDirRange) + 90 - (fish.patrolDirRange / 2);
                    }
                    else {
                        fishDirection = Random.Range(0, fish.patrolDirRange) + 270 - (fish.patrolDirRange / 2);
                    }
                    fishMagnitude = fish.moveSpeed * fish.returnSpeedMult;
                }
            }
            (float xVel, float yVel) = polarToCartesian(fishDirection, fishMagnitude);
            if (xVel > 0) {
                transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            } else {
                transform.localEulerAngles = new Vector3(0f, 0f, 0f);
            }
            if (-fishY < fish.maxDepth)
            {
                yVel = -Mathf.Abs(yVel);
            }
            transform.position += new Vector3(xVel, yVel, 0) * Time.deltaTime;
        }
        else if (state == fishState.hooked) {
	    baitLevel = fish.baitLevel; 
	    if (state == fishState.hooked) {
		//Destroy(hook.hookedFish);
	    }
	    //GameObject clone = Instantiate(gameObject, hook.transform);
	    //hook.hookedFish = clone;
	    //hook.isHooked = true; 
	    //Destroy(gameObject);
        }
	else {
	    // do nothing while its hooked?
	}
    }

    (float xVel, float yVel) polarToCartesian(float direction, float magnitude) {
        return (Mathf.Cos(direction * Mathf.Deg2Rad) * magnitude, Mathf.Sin(direction * Mathf.Deg2Rad) * magnitude); 
    }

}