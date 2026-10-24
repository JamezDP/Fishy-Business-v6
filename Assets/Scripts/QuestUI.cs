using UnityEngine;
using System;

public class QuestUI : MonoBehaviour {
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private Shop shop;
    [SerializeField] private HookControl hook;
    [SerializeField] private GameObject customerSprites;
    [SerializeField] private GameObject button;

    private string[] customers = {"Joe", "Bob", "Robert", "Thomas", "Cornelius", "Chris"};
    private int[] fishIndex = {1,9,14,18,19,20};
    private int[] rewards = {12, 55, 84, 137, 359, 5000};

    private int customerCount = 0;

    public void submitButton() {
        if (hook.hookedFish.GetComponent<FishData>() != null && (hook.hookedFish.GetComponent<FishData>().fishId == fishIndex[customerCount])) {
            shop.addMoney(rewards[customerCount]);
            audioManager.playSoundBell();
            customerSprites.transform.GetChild(customerCount).gameObject.SetActive(false);
            customerCount++;
            customerSprites.transform.GetChild(customerCount).gameObject.SetActive(true);

            if (customerCount > 5) {
                button.SetActive(false);
            }
            hook.ResetHook();
        }
    }
}