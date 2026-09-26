using UnityEngine;

using System;   
using Random = UnityEngine.Random;


public class FishAI : MonoBehaviour {
    private enum fishState {
        patrol, 
        chase,
        home,
        hooked
    }


    private float fishX;
    private float fishY;

    public FishData fish;
    private fishState state;
    private int fishDepth;
    private GameObject hook; 
    [SerializeField] private Transform FishMouth;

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
            if (transform.parent != null) {
                fishX = transform.position.x;
                fishY = transform.position.y;
            }

            float dist_mouth = (FishMouth.position - hook.transform.position).magnitude;
            float dist_fish = (transform.position - hook.transform.position).magnitude;

            if (dist_mouth < fish.hookRadius) {
                state = fishState.hooked;
            }
            else if (dist_fish < fish.detectionRadius) {
                state = fishState.chase;
            }
            else if (fishY > fish.normalDepthMax || fishY < fish.normalDepthMin) {
                state = fishState.home;
            } 
            else {
                if (state == fishState.home && ((2 * fishMagnitude) < (fish.moveSpeed * fish.returnSpeedMult))) {
                    state = fishState.patrol;
                }
            }
        }
    }

    private void fishMove() {
        if (state == fishState.patrol) {
            if ((Random.Range(0, 100) < fish.patrolDirChangeProb && (Time.time - lastDirChangeTime) > fish.patrolDirChangeMinTime) || ((Time.time - lastDirChangeTime) > fish.patrolDirChangeMaxTime)) {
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
            fishMagnitude -= fish.patrolSpeedDecrease;

            (float xVel, float yVel) = polarToCartesian(fishDirection, fishMagnitude);
            transform.position += new Vector3(xVel, yVel, 0) * Time.deltaTime;
        }
        else if (state == fishState.chase) {
            fishDirection = Mathf.Atan2((hook.transform.position - transform.position).y, (hook.transform.position - transform.position).x) * Mathf.Rad2Deg;

            fishMagnitude = fish.moveSpeed * fish.chaseSpeedMult;

            (float xVel, float yVel) = polarToCartesian(fishDirection, fishMagnitude);
            transform.position += new Vector3(xVel, yVel, 0) * Time.deltaTime;
        } 
        else if (state == fishState.home) {
            if ((Random.Range(0, 100) < fish.patrolDirChangeProb && (Time.time - lastDirChangeTime) > fish.patrolDirChangeMinTime) || ((Time.time -      lastDirChangeTime) > fish.patrolDirChangeMaxTime)) {
                lastDirChangeTime = Time.time;

                if (fishY > fish.normalDepthMax) {
                    fishDirection = Random.Range(0, fish.patrolDirRange) + 90 - (fish.patrolDirRange / 2);
                }
                else {
                    fishDirection = Random.Range(0, fish.patrolDirRange) + 270 - (fish.patrolDirRange / 2);
                }
                fishMagnitude = fish.moveSpeed * fish.returnSpeedMult;

                (float xVel, float yVel) = polarToCartesian(fishDirection, fishMagnitude);
                transform.position += new Vector3(xVel, yVel, 0) * Time.deltaTime;
            }
        }
        else {
            
        }
    }

    (float xVel, float yVel) polarToCartesian(float direction, float magnitude) {
        return (Mathf.Cos(direction * Mathf.Deg2Rad) * magnitude, Mathf.Sin(direction * Mathf.Deg2Rad) * magnitude); 
    }

}