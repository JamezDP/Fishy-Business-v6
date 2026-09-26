using UnityEngine;

public class RodSwing : MonoBehaviour
{
    private bool readyToCast = true;
   private bool isSwinging = false;
   private int strength = 0;
   private int maxStrength = 100;
   private int rodAngle = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        if (!isSwinging && readyToCast && Input.GetKeyDown(KeyCode.Space))
        {
            isSwinging = true;
            strength++;
            rodAngle++;
        }
        else if (isSwinging && Input.GetKey(KeyCode.Space))
        {
            strength++;
            rodAngle++;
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
    }

    void Cast()
    {
        readyToCast = false;
        strength = 0;
        rodAngle = 0;
    }
}
