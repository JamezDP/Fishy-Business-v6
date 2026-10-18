using UnityEngine;

public class Shop : MonoBehaviour

{
    private HookControl hook;
    private int money;
    [SerializeField] public GameObject shopUI;
    public GameObject UpgradeUI;
    public GameObject titleScreen;
    public GameObject startButton;
    public GameObject moneyOverlay;
    public GameObject MoneyAmountText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hook = GameObject.FindWithTag("Hook").GetComponent<HookControl>();
        shopUI.SetActive(false);
        UpgradeUI.SetActive(false);
        titleScreen.SetActive(true);
        moneyOverlay.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (GameManager.Instance.currentState == GameManager.gameState.title && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }

        if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.currentState = GameManager.gameState.selling;
            shopUI.SetActive(true);
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.selling && (Input.GetKeyDown(KeyCode.E)|| Input.GetKeyDown(KeyCode.Escape)))
        {
            GameManager.Instance.currentState = GameManager.gameState.idle;
            shopUI.SetActive(false);
            UpgradeUI.SetActive(false);

        }
        if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.R))
        {
            GameManager.Instance.currentState = GameManager.gameState.selling;
            UpgradeUI.SetActive(true);
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.selling && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Escape)))
        {
            GameManager.Instance.currentState = GameManager.gameState.idle;
            shopUI.SetActive(false);
            UpgradeUI.SetActive(false);
        }

        if (hook != null && hook.hookedFish != null && hook.hookedFish.GetComponent<FishData>() != null && GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.S))
        {
            addMoney(hook.hookedFish.GetComponent<FishData>().value);
            hook.ResetHook();
        }

    
    }
    public void StartGame()
    {
        GameManager.Instance.currentState = GameManager.gameState.idle;
        titleScreen.SetActive(false);
    }
    private void addMoney (int amount)
    {
        money += amount;
        moneyOverlay.SetActive(true);
        MoneyAmountText.GetComponent<TMPro.TextMeshProUGUI>().text = money.ToString();
    }
}
