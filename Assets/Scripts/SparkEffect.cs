using UnityEngine;
using System.Collections;

public class SparkEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem sparkParticles;
    [SerializeField] private ParticleSystem bloodParticles;

    private void Start(){
        if (sparkParticles != null)
            sparkParticles.Stop();
        if (bloodParticles != null)
            bloodParticles.Stop();
    }

    public void SpawnSparks(Vector3 position, Vector3 normal, int hitLayer)
    {
    if (sparkParticles == null && bloodParticles == null) return;
    if(hitLayer == LayerMask.NameToLayer("HumanEnemy") && bloodParticles != null)
    {
        bloodParticles.transform.position = position;
        bloodParticles.transform.rotation = Quaternion.LookRotation(normal);

        bloodParticles.Stop();
        bloodParticles.Clear();
        bloodParticles.Play();
    }
    else if (sparkParticles != null && hitLayer == LayerMask.NameToLayer("MachineEnemy"))
    {
        sparkParticles.transform.position = position;
        sparkParticles.transform.rotation = Quaternion.LookRotation(normal);
        sparkParticles.Stop();
        sparkParticles.Clear();
        sparkParticles.Play();
    }

    StartCoroutine(StopAfterBurst());
    }

    private IEnumerator StopAfterBurst(){
        // Wait for the burst duration then stop
        yield return new WaitForSeconds(0.1f);
        if(sparkParticles != null)
            sparkParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if(bloodParticles != null)
            bloodParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
    
    // Wait for existing particles to die out
}