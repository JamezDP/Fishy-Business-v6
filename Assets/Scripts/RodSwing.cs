using UnityEngine;

public class RodSwing : MonoBehaviour
{
    public float strength = 0f;
    public float maxStrength = 100f;
    private float rodAngle = 0f;
    private bool midAir = false;
    public float strengthToVelocityMultiplier = 1f;
    private float yVel = 0f;
    public float gravity = 9.81f;
    [SerializeField] private GameObject hook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (midAir)
        {   
            yVel -= gravity * Time.deltaTime;
            Vector3 hookPosition = hook.transform.position;
            hookPosition += new Vector3(strength * strengthToVelocityMultiplier, yVel, 0) * Time.deltaTime;
            hook.transform.position = hookPosition;
            if (hook.transform.position.y < 0)
            {
                midAir = false;
                strength = 0;
                GameManager.Instance.currentState = GameManager.gameState.fishing;

            }
        } else
        {
            if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.Space))
            {
                GameManager.Instance.currentState = GameManager.gameState.casting;
                strength += Time.deltaTime * 120;
                rodAngle+=60f * Time.deltaTime;
            }
            else if (GameManager.Instance.currentState == GameManager.gameState.casting && Input.GetKey(KeyCode.Space))
            {
                strength += Time.deltaTime * 120;
                rodAngle+=60f * Time.deltaTime;
            }
            else if (GameManager.Instance.currentState == GameManager.gameState.casting && Input.GetKeyUp(KeyCode.Space))
            {
                rodAngle = 0;
                midAir = true;
                yVel = strength * strengthToVelocityMultiplier;                
            }
        }

        if (strength > maxStrength)
        {
            strength = maxStrength;
        }
        if (rodAngle > 90)
        {
            rodAngle = 90;
        }


        transform.localEulerAngles = new Vector3(0, 0, rodAngle);

    }

}
