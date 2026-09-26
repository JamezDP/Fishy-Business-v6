using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum gameState {
        casting,
        selling,
        fishing
    }

    public gameState currentState;

    private void Awake()
    {
        currentState = gameState.casting;
        Instance = this;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

}
