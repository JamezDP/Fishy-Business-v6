using UnityEngine;

public class AudioManager : MonoBehaviour
{


    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip rodClip;
    [SerializeField] private AudioClip bellClip;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip chompClip;
    private int currentSong = 0;
    private float changeSpeed = 3f;

    private AudioSource[] songs;

    void Awake() {
        Transform music = transform.GetChild(0); // child of script aka the container for songs

        songs = new AudioSource[music.childCount];
        for (int i = 0; i < songs.Length; i++)
            {
                songs[i] = music.GetChild(i).GetComponent<AudioSource>();
            }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < songs.Length; i++)
        songs[i].volume = Mathf.MoveTowards(songs[i].volume, i == currentSong ? 1f : 0f, changeSpeed * Time.unscaledDeltaTime);
    }

    public void updateSong (int song) //pass 0, 1, or 2
    {
        currentSong = song;
    }

    public void updateChangeSpeed (float speed) //pass 0, 1, or 2
    {
        changeSpeed = speed;
    }

    public void playSoundRod () {audioSource.PlayOneShot(rodClip); }
    public void playSoundBell () {audioSource.PlayOneShot(bellClip); }
    public void playSoundCoin () {audioSource.PlayOneShot(coinClip); }
    public void playSoundChomp () {audioSource.PlayOneShot(chompClip); }
}
