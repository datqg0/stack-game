using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioSource sfx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip drop;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlaySuccess()
    {
        sfx.PlayOneShot(drop);
    }
}
