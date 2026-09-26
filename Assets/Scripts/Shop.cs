using UnityEngine;

public class Shop : MonoBehaviour

{
    [SerializeField] public GameObject shopUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopUI.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.currentState = GameManager.gameState.selling;
            shopUI.SetActive(true);
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.selling && Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.currentState = GameManager.gameState.idle;
            shopUI.SetActive(false);
        }
    }
}
