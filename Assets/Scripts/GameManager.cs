using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum gameState {
        idle,
        casting,
        selling,
        fishing,
        title
    }

    public gameState currentState;

    private void Awake()
    {
        currentState = gameState.title;
        Instance = this;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

}
