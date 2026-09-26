using UnityEngine;

public class HookControl : MonoBehaviour
{
    public int baitLevel = 1;
    public bool isHooked = false;

    private float yVel = 0f;
    public float maxYVel = 20f;
    public float pullMagnitude = 10f;
    public float gravity = 5f;

    public float hookHomeRadius = 1f;

    private bool isFighting = false;
    private float lastFightChangeTime = 0f;


    [SerializeField] private GameObject hookCamera;
    [SerializeField] private GameObject hookHome;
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

            float dist = (hookHome.transform.position - transform.position).magnitude;

            if (dist < hookHomeRadius)
            {
                yVel = 0f;
                transform.position = hookHome.transform.position;
                GameManager.Instance.currentState = GameManager.gameState.idle;
            }

        if (isHooked) {
        hookedFish.transform.localEulerAngles = new Vector3 (0f, hookedFish.transform.rotation.y, 270f);



        Fight();

        }



            transform.position += new Vector3(0, yVel, 0) * Time.deltaTime;


        }

    }

    void Reel()
    {
        if (Input.GetMouseButton(0))
        {
            float direction = Mathf.Atan2(hookHome.transform.position.y - transform.position.y, hookHome.transform.position.x - transform.position.x);
            transform.position += new Vector3(Mathf.Cos(direction), Mathf.Sin(direction), 0) * pullMagnitude * Time.deltaTime;
            yVel = 0f;
        }
    }

    void Fight() {

    }
}