using UnityEngine;

public class PortalController : MonoBehaviour
{
    public ParticleSystem portalParticles;

    private bool isActive = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!isActive)
            {
                portalParticles.Play();
                isActive = true;
            }
            else
            {
                portalParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                isActive = false;
            }
        }
    }
}
