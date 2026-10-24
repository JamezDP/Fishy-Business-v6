using UnityEngine;

public class AudioManager : MonoBehaviour
{

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip rodClip;
    [SerializeField] private AudioClip bellClip;
    [SerializeField] private AudioClip coinClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void playSoundRod ()
    {
        audioSource.PlayOneShot(rodClip);
    }
    public void playSoundBell ()
    {
        audioSource.PlayOneShot(bellClip);
    }
    public void playSoundCoin ()
    {
        audioSource.PlayOneShot(coinClip);
    }
}
