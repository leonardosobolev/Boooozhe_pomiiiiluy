using UnityEngine;

public class FireController : MonoBehaviour
{
    public ParticleSystem fireEffect;
    public ParticleSystem smokeEffect;
    public ParticleSystem sparklesEffect;
    public void StartFire()
    {
        fireEffect.Play();
        smokeEffect.Play();
        sparklesEffect.Play();
    }
    public void StopFire()
    {
        fireEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        smokeEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        sparklesEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}
