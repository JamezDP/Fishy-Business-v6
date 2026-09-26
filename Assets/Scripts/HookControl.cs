using UnityEngine;

public class HookControl : MonoBehaviour
{

    private int strength = 0;
    private int maxStrength = 100;
    private float rodAngle = 0f;
    private bool isHooked = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.Instance.currentState == GameManager.gameState.casting)
            {
            }
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.currentState == GameManager.gameState.casting)
        {
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.fishing)
        {
        }

    }
}
