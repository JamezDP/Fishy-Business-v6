using UnityEngine;

public class RodSwing : MonoBehaviour
{
    [SerializeField] private AudioManager audioManager;
    private HookControl hookVar;
    [SerializeField] private Shop shop;
    public float strength = 0f;
    public float maxStrength = 100f;
    private float rodAngle = 0f;
    public bool midAir = false;
    public float strengthToVelocityMultiplier = 1f;
    private float yVel = 0f;
    public float gravity = 9.81f;
    private int[] rodPrices = {0, 15, 75, 150, 750};
    private bool[] bought = {true, false, false, false, false};
    [SerializeField] private GameObject hook;
    [SerializeField] private GameObject rodSprites;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hookVar = hook.GetComponent<HookControl>();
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
                audioManager.updateChangeSpeed(1f);
                audioManager.updateSong(0);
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
                audioManager.playSoundRod();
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

    public void RodPreset1()
    {
        Debug.Log("Rod 1 purchased!");
        rodSprites.transform.GetChild(0).gameObject.SetActive(true);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
        strengthToVelocityMultiplier = 0.5f;
        maxStrength = 75f;
        hookVar.rodStrength = 2;
        hookVar.rightBound = 100f;
        hookVar.bottomBound = -150f;
    }

    public void RodPreset2()
    {
        if (shop.money < rodPrices[1] && bought[1] == false)
        {
            Debug.Log("Not enough money to buy this rod!");
            return;
        }
        else if (bought[1] == true)
        {
            Debug.Log("Rod 2 purchased again!");
        shop.coin2.SetActive(false);
        shop.text2.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nAverage Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(true);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            strengthToVelocityMultiplier = 0.5f;
            maxStrength = 125f;
            hookVar.rodStrength = 3;
            hookVar.rightBound = 215f;
            hookVar.bottomBound = -200f;
        }
        else
        {
            Debug.Log("Rod 2 purchased!");
        shop.coin2.SetActive(false);
        shop.text2.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nAverage Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(true);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            shop.subtractMoney(rodPrices[1]);
            strengthToVelocityMultiplier = 0.5f;
            maxStrength = 125f;
            hookVar.rodStrength = 3;
            hookVar.rightBound = 215f;
            hookVar.bottomBound = -200f;
            bought[1] = true;
        }
    }

    public void RodPreset3()
    {
        if (shop.money < rodPrices[2] && bought[2] == false)
        {
            Debug.Log("Not enough money to buy this rod!");
            return;
        }
        else if (bought[2] == true)
        {
            Debug.Log("Rod 3 purchased again!");
        shop.coin3.SetActive(false);
        shop.text3.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nGood Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(true);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            strengthToVelocityMultiplier = 0.5f;
            maxStrength = 200f;
            hookVar.rodStrength = 4;
            hookVar.rightBound = 460f;
            hookVar.bottomBound = -311f;
        }
        else
        {
            Debug.Log("Rod 3 purchased!");
        shop.coin3.SetActive(false);
        shop.text3.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nGood Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(true);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            shop.subtractMoney(rodPrices[2]);
            strengthToVelocityMultiplier = 0.5f;
            maxStrength = 200f;
            hookVar.rodStrength = 4;
            hookVar.rightBound = 460f;
            hookVar.bottomBound = -311f;
            bought[2] = true;
        }
    }

    public void RodPreset4()
    {
        if (shop.money < rodPrices[3] && bought[3] == false)
        {
            Debug.Log("Not enough money to buy this rod!");
            return;
        }
        else if (bought[3] == true)
        {
            Debug.Log("Rod 4 purchased again!");
        shop.coin4.SetActive(false);
        shop.text4.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nSuper Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(true);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            strengthToVelocityMultiplier = 0.65f;
            maxStrength = 200f;
            hookVar.rodStrength = 7;
            hookVar.rightBound = 800f;
            hookVar.bottomBound = -311f;
        }
        else
        {
            Debug.Log("Rod 4 purchased!");
        shop.coin4.SetActive(false);
        shop.text4.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nSuper Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(true);
        rodSprites.transform.GetChild(4).gameObject.SetActive(false);
            shop.subtractMoney(rodPrices[3]);
            strengthToVelocityMultiplier = 0.65f;
            maxStrength = 200f;
            hookVar.rodStrength = 7;
            hookVar.rightBound = 800f;
            hookVar.bottomBound = -311f;
            bought[3] = true;
        }
    }

    public void RodPreset5()
    {
        if (shop.money < rodPrices[4] && bought[4] == false)
        {
            Debug.Log("Not enough money to buy this rod!");
            return;
        }
        else if (bought[4] == true)
        {
            Debug.Log("Rod 5 purchased again!");
        shop.coin5.SetActive(false);
        shop.text5.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nMega Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(true);
            strengthToVelocityMultiplier = 0.78f;
            maxStrength = 200f;
            hookVar.rodStrength = 10;
            hookVar.rightBound = 1050f;
            hookVar.bottomBound = -311f;
        }
        else
        {
            Debug.Log("Rod 5 purchased!");
        shop.coin5.SetActive(false);
        shop.text5.GetComponent<TMPro.TextMeshProUGUI>().text = "(Owned)\nMega Rod";
        rodSprites.transform.GetChild(0).gameObject.SetActive(false);
        rodSprites.transform.GetChild(1).gameObject.SetActive(false);
        rodSprites.transform.GetChild(2).gameObject.SetActive(false);
        rodSprites.transform.GetChild(3).gameObject.SetActive(false);
        rodSprites.transform.GetChild(4).gameObject.SetActive(true);
            shop.subtractMoney(rodPrices[4]);
            strengthToVelocityMultiplier = 0.78f;
            maxStrength = 200f;
            hookVar.rodStrength = 10;
            hookVar.rightBound = 1050f;
            hookVar.bottomBound = -311f;
            bought[4] = true;
        }
        
    }

}
