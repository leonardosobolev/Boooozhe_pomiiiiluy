using UnityEngine;

public class Trigger : MonoBehaviour
{
    public AudioSource audioSource;
    private bool isInsideTrigger = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            audioSource.Play();
            isInsideTrigger = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isInsideTrigger = false;
        }
    }
}
