using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioSource audioSource;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            audioSource.Play();
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            audioSource.Pause();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            audioSource.Stop();
        }
    }
}
