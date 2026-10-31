using System.Collections;
using UnityEngine;


public class Shop : MonoBehaviour

{
    [SerializeField] private AudioManager audioManager;
    private HookControl hook;
    public int money;
    [SerializeField] public GameObject shopUI;
    public GameObject UpgradeUI;
    public GameObject titleScreen;
    public GameObject moneyOverlay;
    public GameObject MoneyAmountText;
    public GameObject AddedMoneyText;
    public GameObject IdleInstructions;
    public GameObject PostTutorialInstructions;
    public GameObject SellInstructions;
    public GameObject coin2;
    public GameObject coin3;
    public GameObject coin4;
    public GameObject coin5;
    public GameObject text2;
    public GameObject text3;
    public GameObject text4;
    public GameObject text5;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hook = GameObject.FindWithTag("Hook").GetComponent<HookControl>();

        titleScreen.SetActive(true);
        shopUI.SetActive(false);
        UpgradeUI.SetActive(false);
        moneyOverlay.SetActive(false);
        AddedMoneyText.SetActive(false);
        IdleInstructions.SetActive(false);
        PostTutorialInstructions.SetActive(false);
        SellInstructions.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (GameManager.Instance.currentState == GameManager.gameState.idle)
        {
            IdleInstructions.SetActive(true);
        }
        else
        {
            IdleInstructions.SetActive(false);
        }

        if (GameManager.Instance.currentState == GameManager.gameState.title && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }

        if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.currentState = GameManager.gameState.selling;
            audioManager.updateChangeSpeed(0.5f);
            audioManager.updateSong(2);
            shopUI.SetActive(true);
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.selling && (Input.GetKeyDown(KeyCode.E)|| Input.GetKeyDown(KeyCode.Escape)))
        {
            GameManager.Instance.currentState = GameManager.gameState.idle;
            shopUI.SetActive(false);
            UpgradeUI.SetActive(false);

        }
        if (GameManager.Instance.currentState == GameManager.gameState.idle && Input.GetKeyDown(KeyCode.Tab))
        {
            GameManager.Instance.currentState = GameManager.gameState.selling;
            audioManager.updateChangeSpeed(0.5f);
            audioManager.updateSong(2);
            UpgradeUI.SetActive(true);
        }
        else if (GameManager.Instance.currentState == GameManager.gameState.selling && (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.Escape)))
        {
            GameManager.Instance.currentState = GameManager.gameState.idle;
            shopUI.SetActive(false);
            UpgradeUI.SetActive(false);
        }

        if (hook != null && hook.hookedFish != null && hook.hookedFish.GetComponent<FishData>() != null && GameManager.Instance.currentState == GameManager.gameState.idle)
        {
            SellInstructions.SetActive(true);
        }
        else
        {
            SellInstructions.SetActive(false);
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
    public void addMoney (int amount)
    {
        audioManager.playSoundCoin();
        money += amount;
        moneyOverlay.SetActive(true);
        MoneyAmountText.GetComponent<TMPro.TextMeshProUGUI>().text = money.ToString();
        AddedMoneyText.GetComponent<TMPro.TextMeshProUGUI>().text = "+" + amount.ToString();
        AddedMoneyText.SetActive(true);
        PostTutorialInstructions.SetActive(true);
        StartCoroutine(HideAddedMoneyText());
    }

    public void subtractMoney (int amount)
    {
        audioManager.playSoundCoin();
        money -= amount;
        moneyOverlay.SetActive(true);
        MoneyAmountText.GetComponent<TMPro.TextMeshProUGUI>().text = money.ToString();
        AddedMoneyText.GetComponent<TMPro.TextMeshProUGUI>().text = "-" + amount.ToString();
        AddedMoneyText.SetActive(true);
        StartCoroutine(HideAddedMoneyText());
    }

    private IEnumerator HideAddedMoneyText()
    {
        yield return new WaitForSeconds(1f);
        AddedMoneyText.SetActive(false);
    }

}
