using UnityEngine;

public class HookControl : MonoBehaviour
{
    [SerializeField] private AudioManager audioManager;
    public int baitLevel = 1;
    public int rodStrength = 2;
    public bool snapped = false;

    private float yVel = 0f;
    public float maxYVel = 20f;
    public float pullMagnitude = 10f;
    public float gravity = 5f;

    public float hookHomeRadius = 1f;

    public float leftBound = 10f;
    public float rightBound = 450f;
    public float bottomBound = -311f;



    [SerializeField] private GameObject hookCamera;
    [SerializeField] private GameObject hookHome;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] public GameObject hookSprites;
    [SerializeField] public RodSwing rod;

    [SerializeField] public GameObject shrimp;

    public GameObject hookedFish;


    // Update is called once per frame
    void Update()
    {
        hookCamera.transform.position = new Vector3(transform.position.x, transform.position.y, hookCamera.transform.position.z);
        if (GameManager.Instance.currentState == GameManager.gameState.fishing)
        {
            if (-yVel < maxYVel)
            {
                yVel -= gravity * Time.deltaTime;
            }

            Reel();

            float dist_squared = (hookHome.transform.position - transform.position).sqrMagnitude;

            if (transform.position.y>-50) {
                    audioManager.updateChangeSpeed(3f);
                    audioManager.updateSong(0);
            }
             if (transform.position.y<-75) {
                    audioManager.updateChangeSpeed(3f);
                    audioManager.updateSong(1);
             }

            if (dist_squared < hookHomeRadius * hookHomeRadius)
            {
                yVel = 0f;
                transform.position = hookHome.transform.position;
                GameManager.Instance.currentState = GameManager.gameState.idle;
                audioManager.updateChangeSpeed(1f);
                audioManager.updateSong(0);
                if (snapped)
                {
                    snapped = false;
                    hookSprites.SetActive(true);
                    baitLevel = 1;
                    shrimp.SetActive(true);
                    hookedFish = shrimp;

                }
            }
            transform.position += new Vector3(0, yVel, 0) * Time.deltaTime;

            if ((transform.position.x < leftBound || transform.position.y < bottomBound || transform.position.x > rightBound) && !snapped)
            {
                snapped = true;
                baitLevel = -1;
                if (hookedFish == shrimp) {
                    hookedFish.SetActive(false);
                }
                else {
                    Destroy(hookedFish);
                }
                hookSprites.SetActive(false);
            }
        }
        lineRenderer.SetPosition(1, gameObject.transform.localPosition);
    }

    void Reel()
    {
        if (Input.GetKey(KeyCode.Space) || snapped)
        {
            Vector3 direction = hookHome.transform.position - transform.position;
            direction.z = 0f;
            direction.Normalize();


            if (transform.position.y >= 0 && transform.position.x >= 75 && !snapped) {
                direction.y = 0f;
            } 

            transform.position += direction * pullMagnitude * Time.deltaTime;

            yVel = 0f;
        }
    }

    public void ResetHook()
    {
        Destroy(hookedFish);
        snapped = false;
        baitLevel = 1;
        hookSprites.SetActive(true);
        shrimp.SetActive(true);
        hookedFish = shrimp;
    }
   
}