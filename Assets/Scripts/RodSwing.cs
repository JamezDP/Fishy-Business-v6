using UnityEngine;

public class RodSwing : MonoBehaviour
{
   private bool isSwinging = false;
   private int strength = 0;
   public int maxStrength = 100;
   private float rodAngle = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!isSwinging && GameManager.Instance.currentState == GameManager.gameState.casting && Input.GetKeyDown(KeyCode.Space))
        {
            isSwinging = true;
            strength++;
            rodAngle+=60f * Time.deltaTime;
        }
        else if (isSwinging && Input.GetKey(KeyCode.Space))
        {
            strength++;
            rodAngle+=60f * Time.deltaTime;
        }

        else if (isSwinging && Input.GetKeyUp(KeyCode.Space))
        {
            Cast();
            isSwinging = false;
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

    void Cast()
    {
        strength = 0;
        rodAngle = 0;
        GameManager.Instance.currentState = GameManager.gameState.fishing;
    }
}
